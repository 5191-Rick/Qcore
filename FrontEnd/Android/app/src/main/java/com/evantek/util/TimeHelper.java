package com.evantek.util;

import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.Date;
import java.util.Locale;

/**
 * Created by Darshan on 1/16/2016.
 */
public class TimeHelper {

    public static final String inputFormat = "HH:mm";

    private Date date;
    private Date dateCompareOne;
    private Date dateCompareTwo;

    SimpleDateFormat inputParser = new SimpleDateFormat(inputFormat, Locale.US);

    public boolean compareDates(String StartTime, String EndTime){
        Date now = new Date();

        int hour = now.getHours();
        int minute = now .getMinutes();

        Date curr = parseDate(hour + ":" + minute);
        dateCompareOne = parseDate(StartTime);
        dateCompareTwo = parseDate(EndTime);

        if ((curr.equals(dateCompareOne) || curr.equals(dateCompareTwo)) || (curr.after(dateCompareOne) && curr.before(dateCompareTwo))) {
            return true;
        }
        return false;
    }

    private Date parseDate(String date) {

        try {
            return inputParser.parse(date);
        } catch (java.text.ParseException e) {
            return new Date(0);
        }
    }
}
