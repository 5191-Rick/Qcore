package com.evantek.evaqueue;

import android.app.Activity;
import android.content.Context;
import android.content.SharedPreferences;
import android.os.AsyncTask;
import android.os.Build;
import android.os.SystemClock;
import android.preference.PreferenceManager;
import android.util.Log;
import android.view.Gravity;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.PopupWindow;
import android.widget.TextView;
import android.widget.Toast;

import com.evantek.util.QMSServiceEntry;
import com.evantek.util.WebserviceCall;

/**
 * Created by Darshan on 12/11/2015.
 */
public class Popup_Conformation extends PopupWindow {

    private Context context;
    private int heightPixels;
    private int widthPixels;
    private boolean LanguageIsEnglish = true;
    private String QueueNumber = "";
    final private boolean chkNavigationButtonsState;

    public Popup_Conformation(Context ctx, int heightPixels, int widthPixels, boolean LanguageIsEnglish, String QueueNumber, boolean chkNavigationButtonsState) {
        super(ctx);

        this.context = ctx;
        this.heightPixels = heightPixels;
        this.widthPixels = widthPixels;
        this.LanguageIsEnglish = LanguageIsEnglish;
        this.QueueNumber = QueueNumber;
        this.chkNavigationButtonsState = chkNavigationButtonsState;
    }

    public void showPopup(Activity v) {

        // Inflate the popup_layout.xml
        LinearLayout viewGroup = (LinearLayout) v.findViewById(R.id.popup_conformation);
        LayoutInflater layoutInflater = (LayoutInflater) context
                .getSystemService(Context.LAYOUT_INFLATER_SERVICE);
        View layout = layoutInflater.inflate(R.layout.popup_conformation, viewGroup);
        layout.measure(View.MeasureSpec.makeMeasureSpec(0, View.MeasureSpec.UNSPECIFIED),
                View.MeasureSpec.makeMeasureSpec(0, View.MeasureSpec.UNSPECIFIED));

        TextView txtPopupQueueNumber = (TextView) layout.findViewById(R.id.textPopupQueueNumber);
        txtPopupQueueNumber.setText(QueueNumber);

        if (LanguageIsEnglish == false) {
            TextView txtPopupTitle = (TextView) layout.findViewById(R.id.textPopupTitle);
            txtPopupTitle.setText(R.string.Popup_Conformation_Title_CH);
            TextView txtPopupSubTitleLine1 = (TextView) layout.findViewById(R.id.textPopupSubTitleLine1);
            txtPopupSubTitleLine1.setText(R.string.Popup_Conformation_Sub_Title_Line1_CH);
            TextView txtPopupSubTitleLine2 = (TextView) layout.findViewById(R.id.textPopupSubTitleLine2);
            txtPopupSubTitleLine2.setText(R.string.Popup_Conformation_Sub_Title_Line2_CH);
        }

        // Creating the PopupWindow
        final PopupWindow popup = new PopupWindow(layout, ViewGroup.LayoutParams.FILL_PARENT, ViewGroup.LayoutParams.FILL_PARENT, true);

        // Clear the default translucent background
        //popup.setBackgroundDrawable(new BitmapDrawable());
        popup.setOutsideTouchable(true);

        //int popupWidth = layout.getMeasuredWidth();
        //int popupHeight = layout.getMeasuredHeight();

        // Some offset to align the popup a bit to the right, and a bit down, relative to button's position.
        //int OFFSET_X = (widthPixels / 2) - (popupWidth / 2);
        //int OFFSET_Y = (heightPixels / 2) - (popupHeight / 2);

        int OFFSET_X = 0;
        int OFFSET_Y = 0;

        if(chkNavigationButtonsState == false)
        {
            if(Build.VERSION.SDK_INT > 11 && Build.VERSION.SDK_INT < 19) { // lower api
                layout.setSystemUiVisibility(View.GONE);
            } else if(Build.VERSION.SDK_INT >= 19) {
                //for new api versions.
                int uiOptions = layout.SYSTEM_UI_FLAG_HIDE_NAVIGATION | layout.SYSTEM_UI_FLAG_IMMERSIVE_STICKY;
                layout.setSystemUiVisibility(uiOptions);
            }
        }

        // Displaying the popup at the specified location, + offsets.
        popup.showAtLocation(layout, Gravity.NO_GRAVITY, OFFSET_X, OFFSET_Y);

        AutoCloseTask oAutoCloseTask = new AutoCloseTask(popup);
        oAutoCloseTask.execute();
    }

    class AutoCloseTask extends AsyncTask<String, Void, String> {

        PopupWindow popup;

        public AutoCloseTask(PopupWindow popup)
        {
            this.popup = popup;
        }

        @Override
        protected String doInBackground(String... params) {

            SystemClock.sleep(5000);

            return "";
        }

        protected void onPostExecute(String result) {
            super.onPostExecute(result);

            popup.dismiss();
        }
    }
}
