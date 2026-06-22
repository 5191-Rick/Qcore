package com.evantek.api;

import static android.content.ContentValues.TAG;

import android.util.Log;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.util.ArrayList;

public class CallApiTool {

    public static final String GETKIOSKGUID = "/api/AndroidKiosk/GetSecretKey";
    public static final String GENERATEJWT = "/api/AndroidKiosk/GenerateJwtToken";
    public static final String GETSERVICE = "/api/AndroidKiosk/GetServiceList";
    public static final String CREATEQUEUE = "/api/AndroidKiosk/CreateQueue";

    public static String getKioskGuid(String baseUrl, String kioskCode) throws IOException, JSONException {
        URL url = new URL(baseUrl + GETKIOSKGUID);
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setRequestMethod("GET");
        conn.setRequestProperty("Content-Type", "application/json");
        conn.setRequestProperty("Android-Kiosk-Code", kioskCode);

        int status = conn.getResponseCode();
        BufferedReader in = new BufferedReader(new InputStreamReader(
                status >= 200 && status < 300 ? conn.getInputStream() : conn.getErrorStream(), "UTF-8"));
        String output;
        StringBuilder result = new StringBuilder();
        while ((output = in.readLine()) != null) {
            result.append(output);
        }
        in.close();

        if (status != 200) {
            throw new IOException("GetSecretKey failed [" + status + "]: " + result);
        }

        JSONObject obj = new JSONObject(result.toString());
        return obj.getString("kioskGuid");
    }

    public static String getJwtToken(String baseUrl, String kioskGuid, String apiKey) throws IOException, JSONException {
        URL url = new URL(baseUrl + GENERATEJWT);
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setRequestMethod("POST");
        conn.setRequestProperty("Authorization", apiKey); // raw key, no "Bearer " prefix
        conn.setRequestProperty("Content-Type", "application/json");
        conn.setDoOutput(true);

        String body = "{ \"kioskGuid\": \"" + kioskGuid + "\" }";
        byte[] bodyBytes = body.getBytes("UTF-8");
        conn.setRequestProperty("Content-Length", String.valueOf(bodyBytes.length));

        try (OutputStream os = conn.getOutputStream()) {
            os.write(bodyBytes);
        }

        int status = conn.getResponseCode();
        BufferedReader in = new BufferedReader(new InputStreamReader(
                status >= 200 && status < 300 ? conn.getInputStream() : conn.getErrorStream(), "UTF-8"));
        String output;
        StringBuilder result = new StringBuilder();
        while ((output = in.readLine()) != null) {
            result.append(output);
        }
        in.close();

        if (status != 200) {
            throw new IOException("GenerateJwtToken failed [" + status + "]: " + result);
        }

        return result.toString().replace("\"", "").trim();
    }

    public static ArrayList<QServiceEvantek> getQService(String baseUrl, String jwtToken) throws IOException, JSONException {
        ArrayList<QServiceEvantek> qServiceArrayList = new ArrayList<>();
        URL url = new URL(baseUrl + GETSERVICE);
        Log.e(TAG, "URL: " + url);
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setRequestProperty("Content-Type", "application/json");
        conn.setRequestProperty("Android-Kiosk-Jwt", jwtToken);
        conn.setRequestMethod("GET");

        int status = conn.getResponseCode();
        BufferedReader in = new BufferedReader(new InputStreamReader(
                status >= 200 && status < 300 ? conn.getInputStream() : conn.getErrorStream(), "UTF-8"));
        String output;

        StringBuffer result = new StringBuffer();
        while ((output = in.readLine()) != null) {
            result.append(output);
        }
        in.close();

        if (status != 200) {
            throw new IOException("GetServiceList failed [" + status + "]: " + result);
        }

        JSONArray jsonArray = new JSONArray(result.toString());
        for (int i = 0; i < jsonArray.length(); i++) {
            JSONObject object = jsonArray.getJSONObject(i);
            QServiceEvantek qService = new QServiceEvantek();
            qService.Guid = object.getString("guid");
            qService.Name = object.getString("name");
            qService.WaitingCount = object.getInt("numberOfWaitingQueues");
            qServiceArrayList.add(qService);
        }
        return qServiceArrayList;
    }

    public static QueueTicketEvantek getQueueTicket(String baseUrl, String jwtToken, String serviceGuid)
            throws IOException, JSONException {

        URL url = new URL(baseUrl + CREATEQUEUE);
        Log.e(TAG, "URL: " + url);
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setRequestMethod("POST");
        conn.setRequestProperty("Content-Type", "application/json; charset=UTF-8");
        conn.setRequestProperty("Android-Kiosk-Jwt", jwtToken);

        String body = "{ \"serviceGuid\": \"" + serviceGuid + "\" }";
        byte[] bodyBytes = body.getBytes("UTF-8");

        conn.setRequestProperty("Content-Length", String.valueOf(bodyBytes.length));
        conn.setRequestProperty("Host", url.getHost());
        conn.setDoOutput(true);

        try (OutputStream os = conn.getOutputStream()) {
            os.write(bodyBytes);
        } catch (Exception e) {
            e.printStackTrace();
        }

        int status = conn.getResponseCode();
        StringBuilder result = new StringBuilder();
        try (BufferedReader in = new BufferedReader(new InputStreamReader(
                status >= 200 && status < 300 ? conn.getInputStream() : conn.getErrorStream(), "UTF-8"))) {
            String line;
            while ((line = in.readLine()) != null) {
                result.append(line);
            }
        }

        if (status != 200) {
            throw new IOException("CreateQueue failed [" + status + "]: " + result);
        }

        JSONObject object = new JSONObject(result.toString());
        QueueTicketEvantek queueTicket = new QueueTicketEvantek();

        queueTicket.Id = object.optString("guid", null);
        queueTicket.QueueNumber = object.optString("queueNumber", null);
        queueTicket.CreateTime = object.optString("createTime", null);
        queueTicket.ServingTime = object.optString("servingTime", null);
        queueTicket.EndTime = object.optString("endTime", null);
        queueTicket.StatusId = object.optInt("statusId", 0);
        queueTicket.StatusName = object.optString("statusName", null);
        queueTicket.ServicePointId = object.optString("servicePointGuid", null);
        queueTicket.ServicePointName = object.optString("servicePointName", null);

        Log.d("Ticket", String.valueOf(queueTicket.CreateTime));

        JSONObject serviceObj = object.optJSONObject("service");
        if (serviceObj != null) {
            QServiceEvantek service = new QServiceEvantek();
            service.Guid = serviceObj.optString("guid", null);
            service.Name = serviceObj.optString("name", null);
            queueTicket.Service = service;
        }

        return queueTicket;
    }
}