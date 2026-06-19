package com.evantek.util;

/**
 * Created by Darshan on 12/5/2015.
 */
public class QMSTicketTemplateEntry {
    public final Integer Template_ID;
    public final String SMS_Template;
    public final String Non_SMS_Template;
    public final Integer Area_ID; // 20181010 MT: Added to support multiple Areas

    public QMSTicketTemplateEntry(int Template_ID, String SMS_Template, String Non_SMS_Template)
    {
        this.Template_ID = Template_ID;
        this.SMS_Template = SMS_Template;
        this.Non_SMS_Template = Non_SMS_Template;
        this.Area_ID = 0; // 20181010 MT: Added to support multiple Areas
    }

    // 20181010 MT: Added to support multiple Areas
    public QMSTicketTemplateEntry(int Template_ID, String SMS_Template, String Non_SMS_Template, Integer AreaId)
    {
        this.Template_ID = Template_ID;
        this.SMS_Template = SMS_Template;
        this.Non_SMS_Template = Non_SMS_Template;
        this.Area_ID = AreaId;
    }
}
