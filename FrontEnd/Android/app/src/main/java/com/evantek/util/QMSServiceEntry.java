package com.evantek.util;

import java.util.Date;


public class QMSServiceEntry {

    public enum Service_List_Type {
        MainServiceList("MainServiceList", 0),
        MissQServiceList("MissQServiceList", 1),
        UnMappedServiceList("UnMappedServiceList", 2);

        private String stringValue;
        private int intValue;
        private Service_List_Type(String toString, int value) {
            stringValue = toString;
            intValue = value;
        }

        @Override
        public String toString() {
            return stringValue;
        }
    }

    public final Integer V8Details_ID;
    public final Integer Area_ID;
    public final Integer Service_ID;
    public final String Service_Name_CH;
    public final String Service_Name_EN;
    public final Integer Sequence_No;
    public final Boolean Available_On_Kiosk;
    public final Integer QMS_Service_ID;
    public final String QMS_Service_Name;
    public final Boolean SMS_Enabled;
    public final String Start_Time;
    public final String End_Time;
    public final Service_List_Type eService_List_Type;

    public QMSServiceEntry(int V8Details_ID, int Area_ID, int Service_ID, String Service_Name_CH, String Service_Name_EN, Integer QMS_Service_ID, String QMS_Service_Name, Integer Sequence_No, Boolean Available_On_Kiosk, Boolean SMS_Enabled, String Start_Time, String End_Time, Service_List_Type eService_List_Type)
    {
        this.V8Details_ID = V8Details_ID;
        this.Area_ID = Area_ID;
        this.Service_ID = Service_ID;
        this.Service_Name_CH = Service_Name_CH;
        this.Service_Name_EN = Service_Name_EN;
        this.Available_On_Kiosk = Available_On_Kiosk;
        this.QMS_Service_ID = QMS_Service_ID;
        this.QMS_Service_Name = QMS_Service_Name;
        this.SMS_Enabled = SMS_Enabled;
        this.Sequence_No = Sequence_No;
        this.Start_Time = Start_Time;
        this.End_Time = End_Time;
        this.eService_List_Type = eService_List_Type;
    }
}
