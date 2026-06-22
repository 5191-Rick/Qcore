package com.evantek.evaqueue;

import static com.evantek.api.CallApiTool.getJwtToken;
import static com.evantek.api.CallApiTool.getKioskGuid;
import static com.evantek.api.CallApiTool.getQService;
import static com.evantek.api.CallApiTool.getQueueTicket;

import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.os.AsyncTask;
import android.os.Build;
import android.preference.PreferenceManager;
import android.os.Bundle;
import android.util.DisplayMetrics;
import android.util.Log;
import android.view.Menu;
import android.view.MenuItem;

import java.util.ArrayList;

import com.evantek.api.QService;
import com.evantek.api.QServiceEvantek;
import com.evantek.api.QueueTicketEvantek;
import com.evantek.util.EntryAdapter;
import com.evantek.util.EntryItem;
import com.evantek.util.Item;
import com.evantek.util.Logger;
import com.evantek.util.QMSServiceEntry;
import com.evantek.util.QMSTicketTemplateEntry;
import com.evantek.util.WebserviceCall;
import com.evantek.util.PrintUtil;

import android.app.Activity;
import android.view.View;
import android.widget.AdapterView;
import android.widget.ImageView;
import android.widget.TextView;
import android.widget.Toast;
import android.widget.AdapterView.OnItemClickListener;
import android.widget.ListView;

import java.io.IOException;
import java.net.ServerSocket;

import java.util.List;

import android.os.Handler;

import org.json.JSONException;

public class MainActivity extends Activity implements SharedPreferences.OnSharedPreferenceChangeListener,OnItemClickListener, Popup_HandPhone.OnSubmitListener, Popup_Password.OnSubmitListener {
    public int loopIsRunning = 0;
    private static final int updateInterval = 5000; // 5 seconds system time
    private Handler handler = new Handler(); // for handling update interval UI
    private static final String TAG = "aswcall";
    ServerSocket serverSocket; //web service call
    Handler updateConversationHandler;
    public static final int SERVERPORT = 8080; //8080

    com.evantek.evaqueue.Common oCommon = new com.evantek.evaqueue.Common();
    ListView listview = null;
    //aws hard coded access token, retrieved from c#
    String accessToken ="eyJraWQiOiI5NjhvT05OUXBnakZqVjJaOVRtYnJqYWZDTHlaejNxUEZneHZueTFTWGZJPSIsImFsZyI6IlJTMjU2In0.eyJzdWIiOiI4NGZlNTdlYS1iNGNkLTRkZWUtYjA2Yi0yNjU2OWQ4OTlmMjQiLCJpc3MiOiJodHRwczpcL1wvY29nbml0by1pZHAuYXAtc291dGhlYXN0LTEuYW1hem9uYXdzLmNvbVwvYXAtc291dGhlYXN0LTFfUXAySjRqMXh1IiwiY2xpZW50X2lkIjoiNGFmN2tuaHA5bDVqc2hhZ29pOHB1bXJ2ZHEiLCJvcmlnaW5fanRpIjoiNTMzNTllZWEtZGRhYi00YTljLWEyOGYtZmFmYjI3YTI4OGMyIiwiZXZlbnRfaWQiOiJiZTVjNDczNS02YzNjLTQwOGEtYWE0NC1hZTIxZjhmNGI2NDUiLCJ0b2tlbl91c2UiOiJhY2Nlc3MiLCJzY29wZSI6ImF3cy5jb2duaXRvLnNpZ25pbi51c2VyLmFkbWluIiwiYXV0aF90aW1lIjoxNzEzMzE3MTc0LCJleHAiOjE3MTM0MDM1NzQsImlhdCI6MTcxMzMxNzE3NCwianRpIjoiNzg1YmQ0Y2YtOWY5MC00OWU4LWJjNGUtNDQzYTZhYWM4OTU4IiwidXNlcm5hbWUiOiJhcGt0ZXN0MSMyIn0.S7tU5v37JFOraJ56_YFPqII2zwUP1ICEvzplFC_HaGcM-9At2inRjszN_E3U-KshIsqvjA-YHW8TxjYXT3UNS_i0kGJn0MHDvJxqoGV6_CiN1G2DQwMzxY79rikzMBCcuzAgqvCK_Kp4nSSXviUvtjVsEDOWjtaov6Txszs3CSxw3fTkqDhLKGfI0LM0F9JusfaB5fCXmWEciHAMQO-ZizeASCdNVbEHRgzCkVPz8JhP0ih4tRVwa1xCnsGwolp_pbbB0unTdgqah2pQ6gARL0d7sJq8cxoSc4rcmfhOzD7vPaPABQ6-xI4C4EL5TVs4Hvn18F64iM5uAwN-mRre7A";
    boolean LanguageIsEnglish = true;
    boolean UsingMainServiceList = true;
    List<QMSTicketTemplateEntry> oTicketTemplayList = null;

    int Password_Type = 0;

    EntryAdapter oEntryAdapter = null;
    //WebserviceCall.Setup_Type eSetupType = WebserviceCall.Setup_Type.EvaQ;  // set up soap url
    WebserviceCall.Setup_Type eSetupType = WebserviceCall.Setup_Type.TAKEQUEUEONLINE;  // set up soap url //web service call is for bank branches, can check in web service call
    int backButtonCount = 0;
    boolean appClosed = false;
    public static boolean isUpdateLoopRunning = true;
    String divFromSettings = "";


    // below code for android app fullScreen
    public void FullScreenOn() {
        if(Build.VERSION.SDK_INT > 11 && Build.VERSION.SDK_INT < 19) { // lower api
            View v = this.getWindow().getDecorView();
            v.setSystemUiVisibility(View.GONE);
        } else if(Build.VERSION.SDK_INT >= 19) {
            //for new api versions.
            View decorView = getWindow().getDecorView();
            int uiOptions = View.SYSTEM_UI_FLAG_HIDE_NAVIGATION | View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY;
            decorView.setSystemUiVisibility(uiOptions);
        }
    }

    public void FullScreenOff() {
        if(Build.VERSION.SDK_INT > 11 && Build.VERSION.SDK_INT < 19) { // lower api
            View v = this.getWindow().getDecorView();
            v.setSystemUiVisibility(View.VISIBLE);
        } else if(Build.VERSION.SDK_INT >= 19) {
            //for new api versions.
            View decorView = getWindow().getDecorView();
            int uiOptions = View.SYSTEM_UI_FLAG_VISIBLE;
            decorView.setSystemUiVisibility(uiOptions);
        }
        getPackageManager().clearPackagePreferredActivities(getPackageName());
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);
        PrintUtil oPrintUtil = new PrintUtil();
        ListView listView = (ListView) findViewById(R.id.listservices);
        SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
        String ServerIP = prefs.getString("pref_server_ip", "https://slapi.takeq.online");
        String KioskCode = prefs.getString("pref_kiosk_id", "");
        String ApiKey = "d4f8c2a7-9e31-4b6d-a8f5-73c91e2b5f4a";

        new Thread(() -> {
            try {
                String KioskGuid = getKioskGuid(ServerIP, KioskCode);
                String jwtToken = getJwtToken(ServerIP, KioskGuid, ApiKey);

                ArrayList<QServiceEvantek> services = getQService(ServerIP, jwtToken);

                runOnUiThread(() -> {
                    ArrayList<Item> menu = new ArrayList<>();
                    for (int i = 0; i < services.size(); i++) {
                        QServiceEvantek s = services.get(i);
                        menu.add(new EntryItem(i, s.Name, s.Guid));
                    }

                    EntryAdapter adapter = new EntryAdapter(this, menu, false);
                    listView.setAdapter(adapter);

                    listView.setOnItemClickListener((parent, view, position, id) -> {
                        Item item = menu.get(position);
                        if (item instanceof EntryItem) {
                            EntryItem entry = (EntryItem) item;
                            new AsyncTask<String, Void, QueueTicketEvantek>() {
                                @Override
                                protected QueueTicketEvantek doInBackground(String... params) {
                                    try {
                                        return getQueueTicket(ServerIP, jwtToken, params[0]);
                                    } catch (Exception e) {
                                        e.printStackTrace();
                                        return null;
                                    }
                                }

                                @Override
                                protected void onPostExecute(QueueTicketEvantek ticket) {
                                    if (ticket != null) {
                                        oPrintUtil.printTicketNew(ticket);
                                    }
                                }
                            }.execute(entry.Guid);
                        }
                    });
                });

            } catch (IOException | JSONException e) {
                e.printStackTrace();
                runOnUiThread(() -> Toast.makeText(this, "Failed to load services.", Toast.LENGTH_LONG).show());
            }
        }).start();

        ImageView imageView = (ImageView) findViewById(R.id.mainLogo);
        imageView.setOnLongClickListener(v -> {
            showSettings(v);
            return true;
        });
    }



    public void onSharedPreferenceChanged(SharedPreferences prefs, String key) {
        //if (key.equals("weightValues")) {
            divFromSettings = prefs.getString("pref_change_div","0");;
        //}
        // etc
    }

    @Override
    protected void onDestroy() {
        super.onDestroy();

        appClosed = true;

        Logger.DebugLog(String.format("In onDestroy!"));
        if (serverSocket != null) {
            try {
                Logger.DebugLog(String.format("Closing Socket Connection!"));
                serverSocket.close();
                serverSocket = null;
            } catch (IOException e) {
                Logger.ErrorLog(e.getMessage());
                e.printStackTrace();
            }
        }
    }

    // press  function for back navigation button
    @Override
    public void onBackPressed()
    {
        if(backButtonCount >= 1)
        {
            appClosed = true;

            Logger.DebugLog(String.format("In onBackPressed!"));
            if (serverSocket != null) {
                try {
                    Logger.DebugLog(String.format("Closing Socket Connection!"));
                    serverSocket.close();
                    serverSocket = null;
                } catch (IOException e) {
                    Logger.ErrorLog(e.getMessage());
                    e.printStackTrace();
                }
            }
            //exit the app
            Intent intent = new Intent(Intent.ACTION_MAIN).setClassName(/* TODO: provide the application ID. For example: */ getPackageName(), "com.evantek.evaqueue.MainActivity");
            intent.addCategory(Intent.CATEGORY_HOME);
            intent.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
            startActivity(intent);

            finish();
        }
        else
        {
            Toast.makeText(this, "Press the back button once again to close the application.", Toast.LENGTH_SHORT).show();
            backButtonCount++;
        }
    }

    public void showSettings(View view)
    {
        SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
        String passwordFromSettings = prefs.getString("pref_switch_menu_pass", "22222");
        boolean chkNavigationButtonsState = prefs.getBoolean("pref_Navigation_Buttons_State", true);

        DisplayMetrics metrics = new DisplayMetrics();
        getWindowManager().getDefaultDisplay().getMetrics(metrics);

        Password_Type = 1;
        Popup_Password popup;
        Context context = this;
        popup = new Popup_Password(Password_Type, context, this, passwordFromSettings, metrics.heightPixels, metrics.widthPixels, chkNavigationButtonsState);
        popup.showPopup(this);
    }

    public void changeMainMenu(View view)
    {
        SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
        String passwordFromSettings = prefs.getString("pref_switch_menu_pass", "22222");
        boolean chkNavigationButtonsState = prefs.getBoolean("pref_Navigation_Buttons_State", true);

        DisplayMetrics metrics = new DisplayMetrics();
        getWindowManager().getDefaultDisplay().getMetrics(metrics);

        Password_Type = 0;
        Popup_Password popup;
        Context context = this;
        popup = new Popup_Password(Password_Type, context, this, passwordFromSettings, metrics.heightPixels, metrics.widthPixels, chkNavigationButtonsState);
        popup.showPopup(this);
    }

    public void passwordValidated(boolean IsValidPassword)
    {
        if(IsValidPassword == false)
            return;

        if(Password_Type == 0) {
            if (UsingMainServiceList == true)
                UsingMainServiceList = false;
            else
                UsingMainServiceList = true;

            ArrayList<Item> items;
            List<QMSServiceEntry> QMSServicesList;
            if (UsingMainServiceList == true) {
                items = oCommon.getMainMenuByLanguage(LanguageIsEnglish);
                QMSServicesList = oCommon.getQMSMainServiceItems();

                TextView txtPriority = (TextView) findViewById(R.id.txtPriority);
                txtPriority.setVisibility(View.INVISIBLE);
            }
            else {
                items = oCommon.getMissQMenuByLanguage(LanguageIsEnglish);
                QMSServicesList = oCommon.getQMSMissQServiceItems();

                TextView txtPriority = (TextView) findViewById(R.id.txtPriority);
                txtPriority.setVisibility(View.VISIBLE);
            }

            if(oEntryAdapter != null) {
                oEntryAdapter.clearAllItems();
            }
            oEntryAdapter = new EntryAdapter(MainActivity.this, items, false);
            listview.setAdapter(oEntryAdapter);

            //SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
            //String ServerIP = prefs.getString("pref_server_ip", "localhost");

           // GetQueueLen oQueueLen = new GetQueueLen(ServerIP, oEntryAdapter, QMSServicesList);
            //oQueueLen.execute();
        }
        else
        {
            Intent intent = new Intent(this, SettingsActivity.class);
            startActivityForResult(intent, 1);
        }
    }

    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        switch(requestCode) {
            case 1:
            {
                SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
                boolean chkNavigationButtonsState = prefs.getBoolean("pref_Navigation_Buttons_State", true);
                if (chkNavigationButtonsState == false) {
                    FullScreenOn();
                }
                else {
                    FullScreenOff();
                }
            }
            break;
        }
    }

    @Override
    public boolean onCreateOptionsMenu(Menu menu) {
        // Inflate the menu; this adds items to the action bar if it is present.
        getMenuInflater().inflate(R.menu.menu_main, menu);
        return true;
    }

    @Override
    public boolean onOptionsItemSelected(MenuItem item) {
        // Handle action bar item clicks here. The action bar will
        // automatically handle clicks on the Home/Up button, so long
        // as you specify a parent activity in AndroidManifest.xml.
        int id = item.getItemId();

        //noinspection SimplifiableIfStatement
        if (id == R.id.action_settings) {
            return true;
        }

        return super.onOptionsItemSelected(item);
    }


    @Override
    public void onItemClick(AdapterView<?> parent, View view, int position, long id)
    {
        SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
        String ServerIP = prefs.getString("pref_server_ip", "localhost");
        HandleClick(position,ServerIP);
    }

    @Override
    public void valueChanged(QService qService, String handPhone, int ButtonID) {
        if(ButtonID == R.id.close_button)
        {
            return;
        }

        SharedPreferences prefs = PreferenceManager.getDefaultSharedPreferences(MainActivity.this);
        String ServerIP = prefs.getString("pref_server_ip", "localhost");
    }

    private void HandleClick(Integer position, String ServerIP) //position is the service categories/services list index, starting from 0
    {
    }

    public void refreshApi(Context context){
        isUpdateLoopRunning = true;
        updateUI(context);
    }

    public void updateUI(Context context) {
    }

    public void exitApp(){
        finish();
    }
}

