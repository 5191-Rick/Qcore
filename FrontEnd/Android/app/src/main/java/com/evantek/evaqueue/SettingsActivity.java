package com.evantek.evaqueue;

import static android.content.ContentValues.TAG;

import android.app.AlertDialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.content.SharedPreferences;
import android.os.Bundle;
import android.preference.Preference;
import android.preference.PreferenceActivity;
import android.preference.PreferenceManager;
import android.preference.SwitchPreference;
import android.util.Log;
import android.widget.TextView;

/**
 * Created by Darshan on 12/8/2015.
 */
public class SettingsActivity extends PreferenceActivity {

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        addPreferencesFromResource(R.xml.preferences);

        SwitchPreference switchPreference = (SwitchPreference) findPreference("exit_preference1");
        SwitchPreference switchPreference2 = (SwitchPreference) findPreference("restart_preference");
        // Set up a listener for the switch preference
        switchPreference.setOnPreferenceChangeListener(new Preference.OnPreferenceChangeListener() {
            @Override
            public boolean onPreferenceChange(Preference preference, Object newValue) {
                // newValue is the new value of the switch (true or false)
                boolean switchValue = (boolean) newValue;
                // Handle the switch click event
                if (switchValue) {
                    // Switch is turned on
                    // Do something here
                    Log.e(TAG,"yes");

                    showConfirmationDialogForExitApp();
                } else {
                    // Switch is turned off
                    // Do something else here
                    Log.e(TAG,"no");
                    showConfirmationDialogForExitApp();
                }

                // Return true to update the preference's state
                return true;
            }
        });

        switchPreference2.setOnPreferenceChangeListener(new Preference.OnPreferenceChangeListener() {
            @Override
            public boolean onPreferenceChange(Preference preference, Object newValue) {
                // newValue is the new value of the switch (true or false)
                boolean switchValue = (boolean) newValue;
                // Handle the switch click event
                if (switchValue) {
                    // Switch is turned on
                    // Do something here
                    Log.e(TAG,"yes");

                    showConfirmationDialogForExitMenu();
                } else {
                    // Switch is turned off
                    // Do something else here
                    Log.e(TAG,"no");
                    showConfirmationDialogForExitMenu();
                }

                // Return true to update the preference's state
                return true;
            }
        });
    }

    public void showConfirmationDialogForExitApp() {

        AlertDialog.Builder alert = new AlertDialog.Builder(SettingsActivity.this);
        alert.setTitle("Exit Application");
        alert.setMessage("Are you sure you want to exit the Application?");

        alert.setPositiveButton("Yes", new DialogInterface.OnClickListener() {
            @Override
            public void onClick(DialogInterface dialog, int which) {
                //finish();
                Intent intent = new Intent(Intent.ACTION_MAIN).setClassName(/* TODO: provide the application ID. For example: */ getPackageName(), "com.evantek.evaqueue.MainActivity");
                intent.addCategory(Intent.CATEGORY_HOME);
                intent.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
                startActivity(intent);

                MainActivity mainActivity = new MainActivity();
                mainActivity.exitApp();
                dialog.dismiss();
            }
        });

        alert.setNegativeButton("No", new DialogInterface.OnClickListener() {

            @Override
            public void onClick(DialogInterface dialog, int which) {
                //SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
                PreferenceManager.setDefaultValues(SettingsActivity.this, R.xml.preferences, false);
                // Use the appropriate editor method based on the type of your preference
//                SharedPreferences.Editor editor = prefs.edit();
//                editor.putBoolean("exit_preference", false);  // Change to the appropriate method for your preference type
//                editor.apply();

                dialog.dismiss();
            }
        });

        alert.show();
    }

    public void showConfirmationDialogForExitMenu() {

        AlertDialog.Builder alert = new AlertDialog.Builder(SettingsActivity.this);
        alert.setTitle("Exit Settings Menu");
        alert.setMessage("Are you sure you want to exit the Settings Menu?");

        alert.setPositiveButton("Yes", new DialogInterface.OnClickListener() {
            @Override
            public void onClick(DialogInterface dialog, int which) {
                MainActivity.isUpdateLoopRunning = false;
                finish();
                MainActivity mainActivity = new MainActivity();
                mainActivity.refreshApi(getApplicationContext());

//                Intent intent = new Intent(Intent.ACTION_MAIN);
//                intent.addCategory(Intent.CATEGORY_HOME);
//                intent.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
//                startActivity(intent);
            }
        });

        alert.setNegativeButton("No", new DialogInterface.OnClickListener() {

            @Override
            public void onClick(DialogInterface dialog, int which) {
                //SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
                PreferenceManager.setDefaultValues(SettingsActivity.this, R.xml.preferences, false);
                // Use the appropriate editor method based on the type of your preference
//                SharedPreferences.Editor editor = prefs.edit();
//                editor.putBoolean("exit_preference", false);  // Change to the appropriate method for your preference type
//                editor.apply();

                dialog.dismiss();
            }
        });

        alert.show();
    }
}