package com.evantek.util;

import java.io.File;
import java.io.IOException;
import java.io.OutputStream;
import java.security.InvalidParameterException;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Locale;

import android.graphics.Bitmap;
import android.graphics.Color;
import android.util.Log;

import com.evantek.api.QueueTicketEvantek;

import android_serialport_api.SerialPort;


public class PrintUtil
{
	private static SerialPort mSerialPortOp=null;
	
    public static SerialPort getSerialPort()
    		throws SecurityException, IOException, InvalidParameterException
	{
	    if (mSerialPortOp == null)
	      mSerialPortOp = new SerialPort(new File("/dev/ttyS1"), 115200, 0, true);

	    return mSerialPortOp;
	}
    
    public static void closeSerialPort()
    {
      if (mSerialPortOp != null)
      {
    	  mSerialPortOp.close();
    	  mSerialPortOp = null;
      }
    }
    
    public static byte[] getGbk(String paramString)
    {
		byte[] arrayOfByte = null;
		try 
		{
			arrayOfByte = paramString.getBytes("GBK");
		}
		catch (Exception   ex) {
			;
		}
		return arrayOfByte;
    	
    }

    public static byte[] CutPaper()
	{
      byte[] arrayOfByte =  new byte[] {0x1D, 0x56, 0x42, 0x00}; 
      return arrayOfByte;
    }

	public static byte[] PrintQRCode(String qrString) {
		/*byte[] dataBytes = qrString.getBytes();
		int dataLen = dataBytes.length;
		//int pLLen = (dataLen % 128); // maybe 256
		//int pHLen = (dataLen / 128);
		int pLLen = 3; // maybe 256
		int pHLen = dataLen;
		byte[] byteHeadArray = new byte[]{0x1d, 0x28, 0x6b, 0x03, 0x00, 0x31, 0x43, 0x04,
				0x1d, 0x28, 0x6b, 0x03, 0x00, 0x31, 0x45, 0x30,
				0x1d, 0x28, 0x6b, (byte)pLLen, (byte)pHLen, 0x31, 0x50, 0x30};


		byte[] byteFootArray = new byte[]{0x1d, 0x28, 0x6b, 0x03, 0x00, 0x31, 0x51, 0x30};*/


		byte[] dataBytes = qrString.getBytes();
		int dataLen = dataBytes.length + 3;
		int pLLen = (dataLen % 128);
		int pHLen = (dataLen / 128);
		byte[] byteHeadArray = new byte[]{0x1d, 0x28, 0x6b, 0x04, 0x00, 0x31, 0x41, 0x32, 0x00, // Set up and print symbol
				0x1d, 0x28, 0x6b, 0x03, 0x00, 0x31, 0x43, 0x06, //0x04, // Set up and print symbol size
				0x1d, 0x28, 0x6b, 0x03, 0x00, 0x31, 0x45, 0x31, // Select the error correction level
				0x1d, 0x28, 0x6b, (byte)pLLen, (byte)pHLen, 0x31, 0x50, 0x30}; // Store the data in the symbol storage area


		byte[] byteFootArray = new byte[]{0x1d, 0x28, 0x6b, 0x03, 0x00, 0x31, 0x51, 0x30}; // Print the symbol data in the symbol storage area

		byte[] arrayOfByte = new byte[byteHeadArray.length + byteFootArray.length + dataBytes.length];
		System.arraycopy(byteHeadArray, 0, arrayOfByte, 0, byteHeadArray.length);
		System.arraycopy(dataBytes, 0, arrayOfByte, byteHeadArray.length, dataBytes.length);
		System.arraycopy(byteFootArray, 0, arrayOfByte, byteHeadArray.length+dataBytes.length, byteFootArray.length);


		return arrayOfByte;
	}

    public static byte[] PrintBarcode(String paramString)
	{
      byte[] arrayOfByte = new byte[13 + paramString.length()];

      arrayOfByte[0] = 0x1D;
      arrayOfByte[1] = 'h';
      arrayOfByte[2] = 0x60;

	  arrayOfByte[3] = 0x1D;
      arrayOfByte[4] = 'w';
      arrayOfByte[5] = 2;

      arrayOfByte[6] = 0x1D;
      arrayOfByte[7] = 'H';
      arrayOfByte[8] = 2;

      arrayOfByte[9] = 0x1D;
      arrayOfByte[10] = 'k';
      arrayOfByte[11] = 0x45;
      arrayOfByte[12] = ((byte)paramString.length());
      System.arraycopy(paramString.getBytes(), 0, arrayOfByte, 13, paramString.getBytes().length);
      return arrayOfByte;
    }
    
    public static byte[] setAlignCenter(char paramChar)
	{
		byte[] arrayOfByte = new byte[3]; 
		arrayOfByte[0] = 0x1B;
		arrayOfByte[1] = 0x61;
		
		switch(paramChar)
		{
			case '2':
				arrayOfByte[2] = 0x01;
				break;
			case '3':
				arrayOfByte[2] = 0x02;
				break;
			default:
				arrayOfByte[2] = 0x00;
				break;
		}
		return arrayOfByte;
    }

    public static byte[] setBold(boolean paramBoolean)
	{
      byte[] arrayOfByte = new byte[3]; 
      arrayOfByte[0] = 0x1B;
      arrayOfByte[1] = 0x45;
      if (paramBoolean)
	  {
    	  arrayOfByte[2] = 0x01;
      }
      else
      {
    	  arrayOfByte[2] = 0x00;  
      }
      return arrayOfByte;
     }
    
    public static byte[] setLineH(int h)
	{
      byte[] arrayOfByte = new byte[3]; 
      arrayOfByte[0] = 0x1B;
      arrayOfByte[1] = 0x33;
      arrayOfByte[2] = (byte)(h & 255);  
      return arrayOfByte;
     }

    public static byte[] setWH(int paramChar)
	{
		byte[] arrayOfByte = new byte[3];
		arrayOfByte[0] = 0x1D;
		arrayOfByte[1] = 0x21;

		switch(paramChar)
		{
			case 1:
				arrayOfByte[2] = 0x01;
				break;
			case 2:
				arrayOfByte[2] = 0x10;
				break;
			case 3:
				arrayOfByte[2] = 0x11;
				break;
			case 4:
				arrayOfByte[2] = 0x20;
				break;
			case 5:
				arrayOfByte[2] = 0x21;
				break;
			case 6:
				arrayOfByte[2] = 0x30;
				break;
			case 7:
				arrayOfByte[2] = 0x31;
				break;
			case 8:
				arrayOfByte[2] = 0x40;
				break;
			case 9:
				arrayOfByte[2] = 0x41;
				break;
			case 10:
				arrayOfByte[2] = 0x50;
				break;
			case 11:
				arrayOfByte[2] = 0x51;
				break;
			case 12:
				arrayOfByte[2] = 0x60;
				break;
			case 13:
				arrayOfByte[2] = 0x61;
				break;
			case 14:
				arrayOfByte[2] = 0x70;
				break;
			case 15:
				arrayOfByte[2] = 0x71;
				break;
			default:
				arrayOfByte[2] = 0x00;
				break;
		}

		return arrayOfByte;
    }

	public static byte[] setCusorPosition(int position)
	{
		byte[] returnText = new byte[4];
		returnText[0] = 0x1B;
		returnText[1] = 0x24;
		returnText[2]=(byte)(position%256);
		returnText[3]=(byte)(position/256);
		return returnText;
	}
   
    public static boolean printBytes(byte[] printText)
    {
    	boolean returnValue=true;
    	try
    	{
    		OutputStream mOutputStream=getSerialPort().getOutputStream();
    		
    		//printText=CutPaper();
    		mOutputStream.write(printText);
    	}
    	catch(Exception ex)
    	{
    		returnValue=false;
    	}
    	return returnValue;
    }
   
    public static boolean printString(String paramString)
    {
    	return printBytes(getGbk(paramString));
    }

	public static boolean printTicketUOB(String QueueNumber, String ServiceName, String CurrentServingQueue)
	{
		//TestFont();

		boolean returnValue=true;
		try
		{
			OutputStream mOutputStream=getSerialPort().getOutputStream();

			int iNum = 0;
			byte[] oldText = null;
			byte[] printText = new byte[8192];

			//String[] parts = ServiceName.split("\\s+");
//			String[] parts = ServiceName.split("\\s{2}");
//
//			String engPart = parts[0]; //+" "+ parts[1];
//
//			String chiPart = parts[1];//parts[2];

//			Log.e("eng","eng: "+engPart);
//			Log.e("chiPart","chiPart: "+chiPart);




			oldText = setAlignCenter('2');
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(1);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(true);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = String.format("Welcome to Evantek").getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(false);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(2);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = ServiceName.getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = String.format("Your Queue Number").getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(7);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(true);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = QueueNumber.getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(false);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(0);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			if(CurrentServingQueue.length() > 2)
			{
				oldText = String.format("Currently Serving: %s", CurrentServingQueue).getBytes();
				System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
				iNum += oldText.length;

				oldText = getGbk("\n");
				System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
				iNum += oldText.length;
			}

			oldText = getGbk("---------------------------------------------");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			//String strTmp = new SimpleDateFormat("EEEE dd MMM yyyy hh:mma").format(RowVersion);


			String strTmp = new SimpleDateFormat("EEEE dd MMM yyyy hh:mma").format(new Date());
			oldText = strTmp.getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = CutPaper();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;


			//SerialPortManager.sendData(printText);
			//SerialPortManager.readDataAsync();
			mOutputStream.write(printText);
		}
		catch(Exception ex)
		{
			returnValue=false;
		}
		return returnValue;
	}


    public static boolean printTicket(String QueueNumber, String ServiceName, String CurrentServingQueue)
    {
    	//TestFont();

    	boolean returnValue=true;
    	try
    	{
    		OutputStream mOutputStream=getSerialPort().getOutputStream();

			int iNum = 0;
			byte[] oldText = null;
			byte[] printText = new byte[8192];

			oldText = setAlignCenter('2');
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(1);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(true);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = String.format("Welcome to UOB").getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(false);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(2);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = ServiceName.getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = String.format("Queue Number").getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(7);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;
			
			oldText = setBold(true);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;
			
			oldText = QueueNumber.getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(false);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(0);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			if(CurrentServingQueue.length() > 2)
			{
				oldText = String.format("Currently Serving: %s", CurrentServingQueue).getBytes();
				System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
				iNum += oldText.length;

				oldText = getGbk("\n");
				System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
				iNum += oldText.length;
			}

			oldText = String.format("To enable SMS Reminder").getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(true);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = String.format("SMS %s to 12345678", QueueNumber).getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setBold(false);
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = setWH(0);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("---------------------------------------------");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;
			
			String strTmp = new SimpleDateFormat("EEEE dd MMM yyyy hh:mma").format(new Date());
			oldText = strTmp.getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = CutPaper();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

    		mOutputStream.write(printText);
    	}
    	catch(Exception ex)
    	{
    		returnValue=false;
    	}
    	return returnValue;
    }

	//web service call
//	public static boolean printTicketNew(String TicketTemplate, String QueueNumber, String ServiceName, String CurrentQueueNumber, String CustomerName, String AgvWTime, String NoOfPeopleAhead) {
//    	return printTicketNew(TicketTemplate, QueueNumber, ServiceName, CurrentQueueNumber, CustomerName, AgvWTime, NoOfPeopleAhead, "");
//	}
//	//web service call
//	public static boolean printTicketNew(String TicketTemplate, String QueueNumber, String ServiceName, String CurrentQueueNumber, String CustomerName, String AgvWTime, String NoOfPeopleAhead, String QrString) {
//
//		boolean returnValue = true;
//		//QrString = "http://evantek.com";
//
//		try
//		{
//			int iNum = 0;
//			byte[] oldText = null;
//			byte[] printText = new byte[8192];
//
//			oldText = setAlignCenter('2');
//			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//			iNum += oldText.length;
//
//			String[] LineByLine = TicketTemplate.split("\r\n");
//			for(int i=0; i < LineByLine.length; i++)
//			{
//				String LineToProcess = LineByLine[i].substring(LineByLine[i].indexOf('=') + 1);
//
//				if(LineToProcess.compareTo("#FONT_ORGANISATION#") == 0)
//				{
//					oldText = setBold(true);
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = setWH(3);
//					System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#FONT_SERVICENAME#") == 0)
//				{
//					oldText = setBold(true);
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = setWH(1);
//					System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#FONT_QUEUENUMBER#") == 0)
//				{
//					oldText = setBold(true);
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = setWH(9);
//					System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#FONT_NORMAL#") == 0)
//				{
//					oldText = setBold(false);
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = setWH(0);
//					System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#FONT_BOLD#") == 0)
//				{
//					oldText = setBold(true);
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = setWH(0);
//					System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#SERVICENAME#") == 0 && ServiceName != null && ServiceName != "")
//				{
//					oldText = ServiceName.getBytes();
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#QUEUENUMBER#") == 0)
//				{
//					oldText = QueueNumber.getBytes();
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#QBARCODE#") == 0)
//				{
//					oldText = PrintBarcode(QueueNumber);
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.indexOf("#QN#") > 0)
//				{
//					oldText = LineToProcess.replace("#QN#", QueueNumber).getBytes();
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#CUSTOMERNAME#") == 0)
//				{
//					if(CustomerName.length() > 0) {
//
//						oldText = CustomerName.getBytes();
//						System.arraycopy(oldText, 0, printText, iNum, oldText.length);
//						iNum += oldText.length;
//
//						oldText = getGbk("\n");
//						System.arraycopy(oldText, 0, printText, iNum, oldText.length);
//						iNum += oldText.length;
//					}
//				}
//				else if(LineToProcess.indexOf("#AWT#") > 0)
//				{
//					if(AgvWTime.length() > 0) {
//						oldText = LineToProcess.replace("#AWT#", AgvWTime).getBytes();
//						System.arraycopy(oldText, 0, printText, iNum, oldText.length);
//						iNum += oldText.length;
//
//						oldText = getGbk("\n");
//						System.arraycopy(oldText, 0, printText, iNum, oldText.length);
//						iNum += oldText.length;
//					}
//				}
//				else if(LineToProcess.indexOf("#NOPA#") > 0)
//				{
//					if(NoOfPeopleAhead.length() > 0) {
//						oldText = LineToProcess.replace("#NOPA#", NoOfPeopleAhead).getBytes();
//						System.arraycopy(oldText, 0, printText, iNum, oldText.length);
//						iNum += oldText.length;
//
//						oldText = getGbk("\n");
//						System.arraycopy(oldText, 0, printText, iNum, oldText.length);
//						iNum += oldText.length;
//					}
//				}
//				else if((LineToProcess.indexOf("#CQN#") > 0) || (LineToProcess.compareTo("#CQN#") == 0))
//				{
//					if(CurrentQueueNumber.length() > 0) {
//						oldText = LineToProcess.replace("#CQN#", CurrentQueueNumber).getBytes();
//						System.arraycopy(oldText, 0, printText, iNum, oldText.length);
//						iNum += oldText.length;
//
//						oldText = getGbk("\n");
//						System.arraycopy(oldText, 0, printText, iNum, oldText.length);
//						iNum += oldText.length;
//					}
//				}
//				else if(LineToProcess.compareTo("#LINEBREAK#") == 0)
//				{
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if (LineToProcess.compareTo("#QRCODE#") == 0) {
//					if (QrString != null && !QrString.trim().isEmpty()) {
//
//						oldText = getGbk(String.format("\nScan the QR code to see our promotions\n"));
//						System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//						iNum += oldText.length;
//
//						oldText = PrintQRCode(QrString);
//						System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//						iNum += oldText.length;
//
//						oldText = getGbk("\n");
//						System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//						iNum += oldText.length;
//					}
//				}
//				else if(LineToProcess.compareTo("#FOOTERLINE#") == 0)
//				{
//				    oldText = getGbk("---------------------------------------------");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else if(LineToProcess.compareTo("#DATETIME#") == 0)
//				{
//					String strTmp = new SimpleDateFormat("EEEE dd MMM yyyy hh:mma").format(new Date());
//					oldText = strTmp.getBytes();
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//				else
//				{
//
//					oldText = String.format("%s", LineToProcess).getBytes();
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//
//					oldText = getGbk("\n");
//					System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//					iNum += oldText.length;
//				}
//			}
//
//			oldText = CutPaper();
//			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
//			iNum += oldText.length;
//
//			OutputStream mOutputStream = getSerialPort().getOutputStream();
//
//			mOutputStream.write(printText);
//
//		}
//		catch(Exception ex)
//		{
//			returnValue=false;
//		}
//		return returnValue;
//	}

    public static boolean printTicketNew(QueueTicketEvantek ticket) {

        boolean returnValue = true;
        Log.d("Ticket", ticket.toString());
        try {
            int iNum = 0;
            byte[] oldText = null;
            byte[] printText = new byte[8192];
            // ALIGN CENTER
            oldText = setAlignCenter('2');
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            // =============================
            // HEADER - "Welcome to UOB"
            // =============================
            oldText = setBold(true);
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = setWH(1);      // medium enlarged text
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("Welcome to Evantek\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            // =============================
            // SERVICE NAME
            // =============================
            oldText = setBold(false);
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk(ticket.Service.Name + "\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            // =============================
            // QUEUE NUMBER LABEL
            // =============================
            oldText = setBold(false);
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = setWH(0);
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            // =============================
            // QUEUE NUMBER BIG FONT
            // =============================
            oldText = setBold(true);
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = setWH(9);   // very large font
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk(ticket.QueueNumber+ "\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            // =============================
            // PEOPLE AHEAD
            // =============================
            oldText = setBold(false);
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = setWH(0);
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("Please proceed to the waiting area\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("Please also note that your queue number\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("may not be called in sequence. Thank you.\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            oldText = getGbk("---------------------------------------------\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            // =============================
            // DATE TIME
            // =============================

            oldText = getGbk(formatDate(ticket.CreateTime) + "\n");
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            // =============================
            // CUT PAPER
            // =============================
            oldText = CutPaper();
            System.arraycopy(oldText, 0, printText, iNum, oldText.length);
            iNum += oldText.length;

            getSerialPort().getOutputStream().write(printText);

        } catch (Exception ex) {
            returnValue = false;
        }

        return returnValue;
    }


    private void TestFont()
	{
		/*
		oldText = setBold(false);
		System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
		iNum += oldText.length;

		for(int j=0; j <= 15; j++)
		{
			oldText = setWH(j);
			System.arraycopy(oldText, 0,  printText,  iNum,  oldText.length);
			iNum += oldText.length;

			String strTmp = String.format("j: %d - ABCDEFGHIJKLMNOPQRSTUVWXYZ!", j);
			oldText = strTmp.getBytes();
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;

			oldText = getGbk("\n");
			System.arraycopy(oldText, 0, printText,  iNum,  oldText.length);
			iNum += oldText.length;
		}*/
	}

    public static byte[] getPrintPictureCmd (Bitmap bm) {
        //获得图像的宽和高
        int width = bm.getWidth();
        int height= bm.getHeight();

        //获得原图的像素
        int pixR = 0;
        int pixG = 0;
        int pixB = 0;

        //定义像素数组
        int[] pixels = new int[width*height];

        int widArray = ((width - 1)/8) + 1;//横向字节数
        int lenArray = widArray * height;//纵向点数
        byte[] dataArray = new byte[lenArray + 8];//定义一个变换后的数据数组

        dataArray[0] = 0x1D;
        dataArray[1] = 0x76;
        dataArray[2] = 0x30;
        dataArray[3] = 0x00;

        dataArray[4] = (byte)widArray;//xL
        dataArray[5] = (byte)(widArray/256);//xH
        dataArray[6] = (byte)height;
        dataArray[7] = (byte)(height/256);

        //获得原图像素
        bm.getPixels(pixels, 0, width, 0, 0, width, height);

        int indexByte = 8;
        dataArray[indexByte] = 0;
        int indexBit = 0;
        for (int i = 0; i < height; i++) {
            for (int j = 0; j < width; j++) {//每一行进行转换，转换完成后，可能最后一个字节需要将数据移到高位
                //获取当前像素值的r部分
                pixR = Color.red(pixels[i*width+j]);
                //获取当前像素值的g部分
                pixG = Color.green(pixels[i*width+j]);
                //获取当前像素值的b部分
                pixB = Color.blue(pixels[i*width+j]);
                //一个临时的变量，保存变换后的值
                //int temp = (int)(0.299*pixR + 0.587*pixG + 0.114*pixB + 0.5);
                if((pixR + pixG + pixB) < 384)
                {
                    dataArray[indexByte] += 0x01;
                }

                ++indexBit;

                if(indexBit < 8)
                {
                    dataArray[indexByte] *= 2;//相当于左移一位
                }
                else
                {
                    indexBit = 0;
                    ++indexByte;
                    if(indexByte < lenArray)
                    {
                        dataArray[indexByte] = 0;
                    }
                }
            }

            if(indexBit != 0)//存在不完整字节，1－7有效位
            {
                while(indexBit < 8)
                {
                    dataArray[indexByte] *= 2;//相当于左移一位
                    ++indexBit;
                }

                indexBit = 0;
                ++indexByte;
                if(indexByte < lenArray)
                {
                    dataArray[indexByte] = 0;
                }
            }
        }
        return dataArray;
    }

    public static String formatDate(String input) {
        String trimmed = input.split("\\.")[0];

        SimpleDateFormat inFmt = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss", Locale.ENGLISH);
        Date date;
        try {
            date = inFmt.parse(trimmed);
        } catch (Exception e) {
            return input;
        }

        SimpleDateFormat outFmt = new SimpleDateFormat("EEEE dd MMM yyyy hh:mma", Locale.ENGLISH);
        String result = outFmt.format(date);
        return result;
    }


}
