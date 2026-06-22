package com.evantek.evaqueue;

import android.app.Activity;
import android.content.Context;
import android.os.Build;
import android.view.Gravity;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.PopupWindow;
import android.widget.TextView;

import com.evantek.api.QService;
import com.evantek.util.QMSServiceEntry;

/**
 * Created by Darshan on 12/7/2015.
 */
public class Popup_HandPhone extends PopupWindow {

    private Context context;
    private OnSubmitListener mListener;
    private QMSServiceEntry oEntry;
    private int heightPixels;
    private int widthPixels;
    private TextView txtHandPhone = null;
    private boolean LanguageIsEnglish = true;
    private Button btnContinue = null;
    final private boolean chkNavigationButtonsState;
    private QService qService;

    public Popup_HandPhone(Context ctx, OnSubmitListener listener, QMSServiceEntry oEntry, int heightPixels, int widthPixels, boolean LanguageIsEnglish, boolean chkNavigationButtonsState) {
        super(ctx);

        this.context = ctx;
        this.mListener = listener;
        this.oEntry = oEntry;
        this.heightPixels = heightPixels;
        this.widthPixels = widthPixels;
        this.LanguageIsEnglish = LanguageIsEnglish;
        this.chkNavigationButtonsState = chkNavigationButtonsState;
    }
    public Popup_HandPhone(Context ctx, OnSubmitListener listener, QService qservice, int heightPixels, int widthPixels, boolean LanguageIsEnglish, boolean chkNavigationButtonsState) {
        super(ctx);

        this.context = ctx;
        this.mListener = listener;
        this.qService = qservice;
        this.heightPixels = heightPixels;
        this.widthPixels = widthPixels;
        this.LanguageIsEnglish = LanguageIsEnglish;
        this.chkNavigationButtonsState = chkNavigationButtonsState;
    }

    public interface OnSubmitListener {
        void valueChanged(QService qService, String handPhone, int ButtonID);
    }

    public void showPopup(Activity v) {

        // Inflate the popup_layout.xml
        LinearLayout viewGroup = (LinearLayout) v.findViewById(R.id.popup);
        LayoutInflater layoutInflater = (LayoutInflater) context
                .getSystemService(Context.LAYOUT_INFLATER_SERVICE);
        View layout = layoutInflater.inflate(R.layout.popup_handphone, viewGroup);
        layout.measure(View.MeasureSpec.makeMeasureSpec(0, View.MeasureSpec.UNSPECIFIED),
                View.MeasureSpec.makeMeasureSpec(0, View.MeasureSpec.UNSPECIFIED));

        txtHandPhone = (TextView) layout.findViewById(R.id.textHandPhone);
        btnContinue = (Button) layout.findViewById(R.id.close_popup);
        btnContinue.setEnabled(false);

        if(LanguageIsEnglish == false)
        {
            TextView txtPopupTitle = (TextView) layout.findViewById(R.id.textPopupTitle);
            txtPopupTitle.setText(R.string.Popup_Title_CH);
            TextView txtPopupSubTitle = (TextView) layout.findViewById(R.id.textPopupSubTitle);
            txtPopupSubTitle.setText(R.string.Popup_Sub_Title_CH);
            btnContinue.setText(R.string.Popup_Continue_CH);
            Button btnSkip = (Button) layout.findViewById(R.id.cancel_popup);
            btnSkip.setText(R.string.Popup_Skip_CH);
            Button btnBackspace = (Button) layout.findViewById(R.id.btnBackspace);
            btnBackspace.setText(R.string.Popup_Clear_CH);
        }

        // Creating the PopupWindow
        final PopupWindow popup = new PopupWindow(layout, ViewGroup.LayoutParams.WRAP_CONTENT, ViewGroup.LayoutParams.WRAP_CONTENT, true);

        // Clear the default translucent background
        //popup.setBackgroundDrawable(new BitmapDrawable());
        popup.setOutsideTouchable(true);

        int popupWidth = layout.getMeasuredWidth();
        int popupHeight = layout.getMeasuredHeight();

        // Some offset to align the popup a bit to the right, and a bit down, relative to button's position.
        int OFFSET_X = (widthPixels/2)-(popupWidth/2);
        int OFFSET_Y = (heightPixels/2)-(popupHeight/2);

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

        // Getting a reference to Close button, and close the popup when clicked.
        ImageView close = (ImageView) layout.findViewById(R.id.close_button);
        close.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                mListener.valueChanged(qService, txtHandPhone.getText().toString(), R.id.close_button);
                popup.dismiss();
            }
        });

        btnContinue.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                mListener.valueChanged(qService, txtHandPhone.getText().toString(), R.id.close_popup);
                popup.dismiss();
            }
        });

        Button skip = (Button) layout.findViewById(R.id.cancel_popup);
        skip.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                mListener.valueChanged(qService, "", R.id.cancel_popup);
                popup.dismiss();
            }
        });

        Button btnNumber0 = (Button) layout.findViewById(R.id.btnNumber0);
        btnNumber0.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "0");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber1 = (Button) layout.findViewById(R.id.btnNumber1);
        btnNumber1.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "1");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber2 = (Button) layout.findViewById(R.id.btnNumber2);
        btnNumber2.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "2");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber3 = (Button) layout.findViewById(R.id.btnNumber3);
        btnNumber3.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "3");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber4 = (Button) layout.findViewById(R.id.btnNumber4);
        btnNumber4.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "4");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber5 = (Button) layout.findViewById(R.id.btnNumber5);
        btnNumber5.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "5");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber6 = (Button) layout.findViewById(R.id.btnNumber6);
        btnNumber6.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "6");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber7 = (Button) layout.findViewById(R.id.btnNumber7);
        btnNumber7.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "7");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber8 = (Button) layout.findViewById(R.id.btnNumber8);
        btnNumber8.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "8");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnNumber9 = (Button) layout.findViewById(R.id.btnNumber9);
        btnNumber9.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                txtHandPhone.setText(curVal + "9");
                curVal = txtHandPhone.getText().toString();
                if(curVal.length() == 8)
                    btnContinue.setEnabled(true);
                else
                    btnContinue.setEnabled(false);
            }
        });

        Button btnBackspace = (Button) layout.findViewById(R.id.btnBackspace);
        //btnBackspace.setBackgroundResource(R.drawable.icon_backspace);
        btnBackspace.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtHandPhone.getText().toString();
                if (curVal.length() > 0) {
                    txtHandPhone.setText(curVal.substring(0, curVal.length() - 1));
                    curVal = txtHandPhone.getText().toString();
                    if(curVal.length() == 8)
                        btnContinue.setEnabled(true);
                    else
                        btnContinue.setEnabled(false);
                }
            }
        });

    }
}
