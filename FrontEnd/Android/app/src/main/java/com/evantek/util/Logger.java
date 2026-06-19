package com.evantek.util;
import android.util.Log;

/**
 * Created by Darshan on 3/10/2017.
 */
public class Logger {
    public final static boolean DEBUG = true;
    private static final int pos = 3;
    public static void DebugLog(String message) {
        if (DEBUG) {
            String fullClassName = Thread.currentThread().getStackTrace()[pos].getClassName();
            String className = fullClassName.substring(fullClassName.lastIndexOf(".") + 1);
            String methodName = Thread.currentThread().getStackTrace()[pos].getMethodName();
            int lineNumber = Thread.currentThread().getStackTrace()[pos].getLineNumber();

            Log.d("QUEUEINFO", className + "." + methodName + "():" + lineNumber + " - " + message);
        }
    }

    public static void ErrorLog(String message) {
        if (DEBUG) {
            String fullClassName = Thread.currentThread().getStackTrace()[pos].getClassName();
            String className = fullClassName.substring(fullClassName.lastIndexOf(".") + 1);
            String methodName = Thread.currentThread().getStackTrace()[pos].getMethodName();
            int lineNumber = Thread.currentThread().getStackTrace()[pos].getLineNumber();

            Log.e("QUEUEINFO", className + "." + methodName + "():" + lineNumber + " - " + message);
        }
    }

    public static void InfoLog(String message) {
        if (DEBUG) {
            String fullClassName = Thread.currentThread().getStackTrace()[pos].getClassName();
            String className = fullClassName.substring(fullClassName.lastIndexOf(".") + 1);
            String methodName = Thread.currentThread().getStackTrace()[pos].getMethodName();
            int lineNumber = Thread.currentThread().getStackTrace()[pos].getLineNumber();

            Log.i("QUEUEINFO", className + "." + methodName + "():" + lineNumber + " - " + message);
        }
    }
}
