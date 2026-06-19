package com.evantek.evaqueue;

import android.app.Activity;
import android.content.Context;
import android.content.SharedPreferences;
import android.os.Build;
import android.preference.PreferenceManager;
import android.view.Gravity;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.PopupWindow;
import android.widget.TextView;
import android.widget.Toast;

import com.evantek.util.QMSServiceEntry;

/**
 * Created by Darshan on 12/8/2015.
 */
public class Popup_Password extends PopupWindow {

    final public int Password_Type;
    final public Context context;
    final private OnSubmitListener mListener;
    final private int heightPixels;
    final private int widthPixels;
    final private String passwordFromSettings;
    private TextView txtPassword = null;
    final private boolean chkNavigationButtonsState;

    public Popup_Password(int Password_Type, Context ctx, OnSubmitListener listener, String passwordFromSettings, int heightPixels, int widthPixels, boolean chkNavigationButtonsState) {
        super(ctx);

        this.Password_Type = Password_Type;
        this.context = ctx;
        this.mListener = listener;
        this.heightPixels = heightPixels;
        this.widthPixels = widthPixels;
        this.passwordFromSettings = passwordFromSettings;
        this.chkNavigationButtonsState = chkNavigationButtonsState;
    }

    public interface OnSubmitListener {
        void passwordValidated(boolean IsValidPassword);
    }

    public void showPopup(Activity v) {

        // Inflate the popup_layout.xml
        LinearLayout viewGroup = (LinearLayout) v.findViewById(R.id.popup);
        LayoutInflater layoutInflater = (LayoutInflater) context
                .getSystemService(Context.LAYOUT_INFLATER_SERVICE);
        View layout = layoutInflater.inflate(R.layout.popup_password, viewGroup);
        layout.measure(View.MeasureSpec.makeMeasureSpec(0, View.MeasureSpec.UNSPECIFIED),
                View.MeasureSpec.makeMeasureSpec(0, View.MeasureSpec.UNSPECIFIED));

        txtPassword = (TextView) layout.findViewById(R.id.textPassword);

        if(Password_Type == 1)
        {
            TextView txtPopupTitle = (TextView) layout.findViewById(R.id.textPopupTitle);
            txtPopupTitle.setText("Change Settings!");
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
        Button btnContinue = (Button) layout.findViewById(R.id.close_popup);
        btnContinue.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                if (curVal.compareTo(passwordFromSettings) == 0) {
                    mListener.passwordValidated(true);
                    popup.dismiss();
                } else {
                    Toast.makeText(v.getContext(), "Invalid Password! Please try again!", Toast.LENGTH_SHORT).show();
                }
            }
        });

        ImageView close = (ImageView) layout.findViewById(R.id.close_button);
        close.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                mListener.passwordValidated(false);
                popup.dismiss();
            }
        });

        Button skip = (Button) layout.findViewById(R.id.cancel_popup);
        skip.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                mListener.passwordValidated(false);
                popup.dismiss();
            }
        });

        Button btnNumber0 = (Button) layout.findViewById(R.id.btnNumber0);
        btnNumber0.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "0");
            }
        });

        Button btnNumber1 = (Button) layout.findViewById(R.id.btnNumber1);
        btnNumber1.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "1");
            }
        });

        Button btnNumber2 = (Button) layout.findViewById(R.id.btnNumber2);
        btnNumber2.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "2");
            }
        });

        Button btnNumber3 = (Button) layout.findViewById(R.id.btnNumber3);
        btnNumber3.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "3");
            }
        });

        Button btnNumber4 = (Button) layout.findViewById(R.id.btnNumber4);
        btnNumber4.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "4");
            }
        });

        Button btnNumber5 = (Button) layout.findViewById(R.id.btnNumber5);
        btnNumber5.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "5");
            }
        });

        Button btnNumber6 = (Button) layout.findViewById(R.id.btnNumber6);
        btnNumber6.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "6");
            }
        });

        Button btnNumber7 = (Button) layout.findViewById(R.id.btnNumber7);
        btnNumber7.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "7");
            }
        });

        Button btnNumber8 = (Button) layout.findViewById(R.id.btnNumber8);
        btnNumber8.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "8");
            }
        });

        Button btnNumber9 = (Button) layout.findViewById(R.id.btnNumber9);
        btnNumber9.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                txtPassword.setText(curVal + "9");
            }
        });

        Button btnBackspace = (Button) layout.findViewById(R.id.btnBackspace);
        //btnBackspace.setBackgroundResource(R.drawable.icon_backspace);
        btnBackspace.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String curVal = txtPassword.getText().toString();
                if (curVal.length() > 0) {
                    txtPassword.setText(curVal.substring(0, curVal.length() - 1));
                }
            }
        });
    }
}
