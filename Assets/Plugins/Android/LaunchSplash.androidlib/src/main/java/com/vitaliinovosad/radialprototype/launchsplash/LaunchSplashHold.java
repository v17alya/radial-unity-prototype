package com.vitaliinovosad.radialprototype.launchsplash;

import android.app.Activity;
import android.app.Application;
import android.content.ComponentName;
import android.content.ContentProvider;
import android.content.Context;
import android.content.ContentValues;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.window.SplashScreenView;

/**
 * Keeps the launch screen over the launcher activity until Unity has drawn its first frame, then removes it without a
 * fade, so no blank frame shows between the launch icon and the game's first frame. The activity's window carries its
 * own launch screen from its first frame: an overlay with the icon at the launch size, because Unity's surface draws
 * white frames before its first one. On Android 12+ the system splash (the same icon) is removed the moment the system
 * hands it to the app, without its exit fade: the overlay is already under it, while the handed-over splash view can draw
 * a frame without its icon. Registered as a provider so it runs at process start, before the launcher activity is
 * created. Only the launcher activity, and only its first instance in the process, is held: a splash the system builds
 * from a snapshot (a warm or restored start) is the system's own and is not held.
 */
public final class LaunchSplashHold extends ContentProvider {
    // A Unity start that never calls release() must not hang on the launch screen.
    private static final long MaxHoldMillis = 10000L;

    private static final Handler s_mainHandler = new Handler(Looper.getMainLooper());
    private static final Runnable s_capRunnable = LaunchSplashHold::removeSplash;

    private static boolean s_attached;
    private static boolean s_released;
    private static Activity s_heldActivity;
    private static View s_overlay;

    /**
     * The launch icon's size in pixels, from the same dimen the window background and the launch overlay use, so Unity draws
     * its own launch icon at the size the system drew it.
     */
    public static int launchIconSizePx(Context context) {
        return context.getResources().getDimensionPixelSize(R.dimen.radial_launch_icon_size);
    }

    /** Called from Unity after its first frame is on screen. */
    public static void release() {
        s_mainHandler.post(LaunchSplashHold::removeSplash);
    }

    private static void removeSplash() {
        s_released = true;
        s_mainHandler.removeCallbacks(s_capRunnable);
        if (s_overlay != null) {
            ViewParent parent = s_overlay.getParent();
            if (parent instanceof ViewGroup) {
                ((ViewGroup) parent).removeView(s_overlay);
            }

            s_overlay = null;
        }
    }

    @Override
    public boolean onCreate() {
        Application application = (Application) getContext().getApplicationContext();
        Intent launchIntent = application.getPackageManager().getLaunchIntentForPackage(application.getPackageName());
        final ComponentName launcher = launchIntent == null ? null : launchIntent.getComponent();
        application.registerActivityLifecycleCallbacks(new Application.ActivityLifecycleCallbacks() {
            @Override
            public void onActivityCreated(Activity activity, Bundle savedInstanceState) {
                // A restore after a background kill can recreate an SDK activity (an open ad) first: only Unity's
                // launcher activity carries the launch icon.
                if (s_attached || launcher == null || !launcher.equals(activity.getComponentName())) {
                    return;
                }

                s_attached = true;
                s_heldActivity = activity;
                s_mainHandler.postDelayed(s_capRunnable, MaxHoldMillis);
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.S) {
                    activity.getSplashScreen().setOnExitAnimationListener(SplashScreenView::remove);
                }
            }

            @Override
            public void onActivityStarted(Activity activity) {
                // Unity has set its content by now and nothing has been drawn yet.
                if (activity == s_heldActivity && s_overlay == null && !s_released) {
                    addOverlay(activity);
                }
            }

            @Override
            public void onActivityDestroyed(Activity activity) {
                if (activity == s_heldActivity) {
                    removeSplash();
                    s_heldActivity = null;
                }
            }

            @Override public void onActivityResumed(Activity activity) { }
            @Override public void onActivityPaused(Activity activity) { }
            @Override public void onActivityStopped(Activity activity) { }
            @Override public void onActivitySaveInstanceState(Activity activity, Bundle outState) { }
        });
        return true;
    }

    // On the decor view, not the content frame: it covers the whole window like the window background does, and survives
    // Unity replacing the activity's content.
    private static void addOverlay(Activity activity) {
        FrameLayout overlay = new FrameLayout(activity);
        overlay.setBackgroundColor(activity.getResources().getColor(R.color.radial_launch_background, null));
        ImageView icon = new ImageView(activity);
        icon.setImageResource(R.drawable.radial_launch_splash_art);
        icon.setScaleType(ImageView.ScaleType.FIT_XY);
        int size = launchIconSizePx(activity);
        overlay.addView(icon, new FrameLayout.LayoutParams(size, size, Gravity.CENTER));
        ((ViewGroup) activity.getWindow().getDecorView()).addView(
            overlay, new ViewGroup.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.MATCH_PARENT));
        s_overlay = overlay;
    }

    @Override public Cursor query(Uri uri, String[] projection, String selection, String[] selectionArgs, String sortOrder) { return null; }
    @Override public String getType(Uri uri) { return null; }
    @Override public Uri insert(Uri uri, ContentValues values) { return null; }
    @Override public int delete(Uri uri, String selection, String[] selectionArgs) { return 0; }
    @Override public int update(Uri uri, ContentValues values, String selection, String[] selectionArgs) { return 0; }
}
