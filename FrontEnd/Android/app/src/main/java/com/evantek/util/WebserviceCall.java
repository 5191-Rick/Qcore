package com.evantek.util;

import android.os.Debug;
import android.util.Log;

import org.apache.http.HttpEntity;
import org.apache.http.HttpResponse;
import org.apache.http.client.methods.HttpGet;
import org.apache.http.impl.client.DefaultHttpClient;
import org.apache.http.util.EntityUtils;
import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapPrimitive;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;
import org.w3c.dom.Document;
import org.w3c.dom.NodeList;
import org.xml.sax.InputSource;

import java.io.StringReader;
import java.net.URI;
import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

import javax.xml.parsers.DocumentBuilder;
import javax.xml.parsers.DocumentBuilderFactory;

/**
 * @author AndroidExample DotNetWebService Class
 * 
 */
public class WebserviceCall 
{
	public enum Setup_Type {
		DBS("DBS", 0),
		EvaQ("EvaQ", 1),
		REP("REP", 2),
		LAB("LAB", 3),
		TAKEQUEUEONLINE("TAKEQUEUEONLINE",4);


		private String stringValue;
		private int intValue;
		private Setup_Type(String toString, int value) {
			stringValue = toString;
			intValue = value;
		}

		@Override
		public String toString() {
			return stringValue;
		}
	}

	/* DBS URLS */
	private static String DBS_NAMESPACE = "http://tempuri.org/";
	private static String DBS_URL = "http://%s/wsDBS/DBS.asmx";
	private static String DBS_SOAP_ACTION = "http://tempuri.org/";

	private static String DBS_URL_V8 = "http://%s/DBS.WSV8/";

	/* EvaQ URLS */
	private static String EVAQ_NAMESPACE = "http://tempuri.org/";
	private static String EVAQ_URL = "http://%s/EvaQWS/DispenserEVA.asmx";
	private static String EVAQ_SOAP_ACTION = "http://tempuri.org/";
	private static String EVAQ_URL_V8 = "http://%s/V8.WSV8/";

	/* REP URLS */
	private static String REP_NAMESPACE = "http://evantek.com/";
	private static String REP_URL = "http://%s/polyws/CDC.asmx";
	private static String REP_SOAP_ACTION = "http://evantek.com/";

	private static String REP_URL_V8 = "http://%s/V8.WSV8/";

	/* LAB URLS */
	private static String LAB_NAMESPACE = "http://evantek.com/";
	private static String LAB_URL = "http://%s/tllws/CDC.asmx";
	private static String LAB_SOAP_ACTION = "http://evantek.com/";

	private static String LAB_URL_V8 = "http://%s/V8.WSV8/";

	public String DBS_RequestQueue(String ServerIP, int serviceID, String handPhone)
	{
		String resTxt = "-NA-";

		// Create request
		SoapObject request = new SoapObject(DBS_NAMESPACE, "RequestQueue"); //service namespace and method name

		// Property(pi) which holds input parameters
		PropertyInfo pi = new PropertyInfo();
		pi.setName("userID");
		pi.setValue("8888");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("counterID");
		pi.setValue(2);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("serviceID");
		pi.setValue(serviceID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("name");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("nric");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("handphone");
		pi.setValue(handPhone);
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printerNo");
		pi.setValue(0);
		pi.setType(Integer.class);
		request.addProperty(pi);

		// Create envelope
		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11); //specify soap version
		envelope.dotNet = true;  // webservice is dotnet webservice

		// Set output SOAP object
		envelope.setOutputSoapObject(request);

		String FullURL = String.format(DBS_URL, ServerIP);

		Logger.DebugLog(String.format("In GetTicketTemplate: %s, %d, %s, %s!", ServerIP, serviceID, handPhone, FullURL));

		// Create HTTP call object
		HttpTransportSE androidHttpTransport = new HttpTransportSE(FullURL);

		try
		{
			// Invoke web service
			androidHttpTransport.call(DBS_SOAP_ACTION + "RequestQueue", envelope); // namespce+method name

			Object res = envelope.getResponse();
			if(res instanceof  SoapObject)
			{
				SoapObject response = (SoapObject) res;
				int iCount = response.getPropertyCount();
				if(iCount >= 4)
				{
					Object r1 = response.getProperty(1);
					if(r1 instanceof  SoapPrimitive)
					{
						SoapPrimitive oSP = (SoapPrimitive) r1;
						resTxt = oSP.toString();
					}
				}
				else
				{
					// for debugging
					//resTxt = response.toString();
				}
			}
		}
		catch (Exception e)
		{
			// for debugging
			//resTxt = e.getMessage();
			e.printStackTrace();
		}

		return resTxt;
	}

	public String EvaQ_RequestQueue(String ServerIP, int areaID, int serviceID, String handPhone)
	{
		String resTxt = "";

		// Create request
		SoapObject request = new SoapObject(EVAQ_NAMESPACE, "RequestQueue");

		// Property which holds input parameters
		PropertyInfo pi = new PropertyInfo();
		pi.setName("dispenserID");
		pi.setValue(1);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("areaID");
		pi.setValue(areaID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("serviceID");
		pi.setValue(serviceID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerName");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerNRIC");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerHandphone");
		pi.setValue(handPhone);
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printerTemplateID");
		pi.setValue(1);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("cardType");
		pi.setValue(0);
		pi.setType(Integer.class);
		request.addProperty(pi);

		// Create envelope
		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
		envelope.dotNet = true;

		// Set output SOAP object
		envelope.setOutputSoapObject(request);

		String FullURL = String.format(EVAQ_URL, ServerIP);

		// Create HTTP call object
		HttpTransportSE androidHttpTransport = new HttpTransportSE(FullURL);

		try
		{
			// Invoke web service
			androidHttpTransport.call(EVAQ_SOAP_ACTION + "RequestQueue", envelope);

			Object res = envelope.getResponse();
			if(res instanceof  SoapObject)
			{
				SoapObject response = (SoapObject) res;
				int iCount = response.getPropertyCount();
				if(iCount == 7)
				{
					Object Q = response.getProperty(2);
					if(Q instanceof  SoapPrimitive)
					{
						SoapPrimitive oSP = (SoapPrimitive) Q;
						resTxt += oSP.toString() + "|";
					}
					Object CQ = response.getProperty(4);
					if(CQ instanceof  SoapPrimitive)
					{
						SoapPrimitive oSP = (SoapPrimitive) CQ;
						resTxt += oSP.toString() + "|";
					}

					// Average Waiting Time
					resTxt += "0|";

					Object A = response.getProperty(5);
					if(A instanceof  SoapPrimitive)
					{
						SoapPrimitive oSP = (SoapPrimitive) A;
						resTxt += oSP.toString() + "|";
					}
				}
			}
		}
		catch (Exception e)
		{
			e.printStackTrace();
		}

		return resTxt;
	}

	public String REP_RequestQueue(String ServerIP, int areaID, int serviceID)
	{
		String resTxt = "-NA-";

		// Create request
		SoapObject request = new SoapObject(REP_NAMESPACE, "RequestNonApptQueueEx");

		// Property which holds input parameters
		PropertyInfo pi = new PropertyInfo();
		pi.setName("printerID");
		pi.setValue(1);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printerTemplateID");
		pi.setValue(1);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("numTickets");
		pi.setValue(1);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("areaID");
		pi.setValue(areaID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("serviceID");
		pi.setValue(serviceID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerName");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerNRIC");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerHandphone");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerReference");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("remarks");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printLabel1");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printLabel2");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printLabel3");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printLabel4");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("assignServiceID");
		pi.setValue(serviceID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		// Create envelope
		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
		envelope.dotNet = true;

		// Set output SOAP object
		envelope.setOutputSoapObject(request);

		String FullURL = String.format(REP_URL, ServerIP);

		// Create HTTP call object
		HttpTransportSE androidHttpTransport = new HttpTransportSE(FullURL);

		try
		{
			// Invoke web service
			androidHttpTransport.call(REP_SOAP_ACTION + "RequestNonApptQueueEx", envelope);

			Object res = envelope.getResponse();
			if(res instanceof  SoapObject)
			{
				SoapObject response = (SoapObject) res;
				int iCount = response.getPropertyCount();
				if(iCount == 3)
				{
					Object r = response.getProperty(2);
					if(r instanceof  SoapPrimitive)
					{
						SoapPrimitive oSP = (SoapPrimitive) r;
						resTxt = oSP.toString();
					}
				}
			}
		}
		catch (Exception e)
		{
			e.printStackTrace();
		}

		return resTxt;
	}

	public String LAB_RequestQueue(String ServerIP, int areaID, int serviceID)
	{
		String resTxt = "-NA-";

		// Create request
		SoapObject request = new SoapObject(LAB_NAMESPACE, "RequestNonApptQueueEx");

		// Property which holds input parameters
		PropertyInfo pi = new PropertyInfo();
		pi.setName("printerID");
		pi.setValue(1);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printerTemplateID");
		pi.setValue(1);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("numTickets");
		pi.setValue(1);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("areaID");
		pi.setValue(areaID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("serviceID");
		pi.setValue(serviceID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerName");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerNRIC");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerHandphone");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("customerReference");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("remarks");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printLabel1");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printLabel2");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printLabel3");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("printLabel4");
		pi.setValue("");
		pi.setType(String.class);
		request.addProperty(pi);

		pi = new PropertyInfo();
		pi.setName("assignServiceID");
		pi.setValue(serviceID);
		pi.setType(Integer.class);
		request.addProperty(pi);

		// Create envelope
		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
		envelope.dotNet = true;

		// Set output SOAP object
		envelope.setOutputSoapObject(request);

		String FullURL = String.format(LAB_URL, ServerIP);

		// Create HTTP call object
		HttpTransportSE androidHttpTransport = new HttpTransportSE(FullURL);

		try
		{
			// Invoke web service
			androidHttpTransport.call(LAB_SOAP_ACTION + "RequestNonApptQueueEx", envelope);

			Object res = envelope.getResponse();
			if(res instanceof  SoapObject)
			{
				SoapObject response = (SoapObject) res;
				int iCount = response.getPropertyCount();
				if(iCount == 5)
				{
					Object r = response.getProperty(2);
					if(r instanceof  SoapPrimitive)
					{
						SoapPrimitive oSP = (SoapPrimitive) r;
						resTxt = oSP.toString() + "|";
					}
					Object CQ = response.getProperty(4);
					if(CQ instanceof  SoapPrimitive)
					{
						SoapPrimitive oSP = (SoapPrimitive) CQ;
						resTxt += oSP.toString() + "|";
					}
				}
			}
		}
		catch (Exception e)
		{
			e.printStackTrace();
		}

		return resTxt;
	}


	public List<QMSServiceEntry> GetServiceList(Setup_Type eSetup_Type, String ServerIP, String ServiceType)
	{
		if(eSetup_Type == Setup_Type.DBS)
		{
			return getServiceList(DBS_URL_V8, ServerIP, ServiceType);
		}
		else if(eSetup_Type == Setup_Type.REP)
		{
			//return getServiceList(REP_URL_V8, ServerIP, ServiceType);
			return getServiceList(REP_URL_V8, ServerIP, "GetAllServicesByIPAddress", "ServiceV8MgrRest.svc");
		}
		else if(eSetup_Type == Setup_Type.LAB)
		{
			//return getServiceList(LAB_URL_V8, ServerIP, ServiceType);
			return getServiceList(LAB_URL_V8, ServerIP, "GetAllServicesByIPAddress", "ServiceV8MgrRest.svc");
		}

		//return getServiceList(EVAQ_URL_V8, ServerIP, ServiceType);
		return getServiceList(EVAQ_URL_V8, ServerIP, "GetAllServicesByIPAddress", "ServiceV8MgrRest.svc");
	}

    private List<QMSServiceEntry> getServiceList(String SetupURL, String ServerIP, String ServiceType) {
        return getServiceList(SetupURL, ServerIP, ServiceType, "");
    }

	private List<QMSServiceEntry> getServiceList(String SetupURL, String ServerIP, String ServiceType, String ServiceMgr)
	{
        ServiceMgr = ServiceMgr == "" ? "ServicesMgrRest.svc" : ServiceMgr;

		List<QMSServiceEntry> listServices = new ArrayList<QMSServiceEntry>();
		try
		{
			DefaultHttpClient httpClient = new DefaultHttpClient();
			String FullURL = String.format(SetupURL, ServerIP);
			//URI uri = new URI(FullURL + "ServicesMgrRest.svc/" + ServiceType);
            URI uri = new URI(FullURL + ServiceMgr + "/" + ServiceType);

			Logger.DebugLog(String.format("In GetServiceList: %s, %s, %s!", ServerIP, ServiceType, uri));

			HttpGet httpget = new HttpGet(uri);
			httpget.setHeader("Accept", "application/xml");
			httpget.setHeader("Content-type", "application/json; charset=utf-8");

			HttpResponse response = httpClient.execute(httpget);
			HttpEntity responseEntity = response.getEntity();
			if(responseEntity instanceof HttpEntity)
			{
				String xmlRecords = EntityUtils.toString(responseEntity);
				if(xmlRecords instanceof String)
				{
					DocumentBuilderFactory factory = DocumentBuilderFactory.newInstance();
					DocumentBuilder builder = factory.newDocumentBuilder();
					Document xmlDoc = builder.parse(new InputSource(new StringReader(xmlRecords)));
					if(xmlDoc != null)
					{
						NodeList TopNode = xmlDoc.getChildNodes();
						if(TopNode != null)
						{
							NodeList ResultNode = TopNode.item(0).getChildNodes();
							if(ResultNode != null)
							{
								// ResultCode
								String ResultCode = ResultNode.item(0).getChildNodes().item(0).getNodeValue();
								if(ResultCode instanceof String)
								{

								}
								if(ResultCode.compareTo("1") == 0) {
									NodeList ServiceNodeList = ResultNode.item(2).getChildNodes();
									for(int i = 0; i < ServiceNodeList.getLength(); i++)
									{
										Integer Area_ID = 0;
										Integer V8Details_ID = 0;
										Integer Service_ID = 0;
										String Service_Name_CH = "";
										String Service_Name_EN = "";
										Integer Sequence_No = 0;
										Boolean Available_On_Kiosk = false;
										Integer QMS_Service_ID = 0;
										String QMS_Service_Name = "";
										Boolean SMS_Enabled = false;
										String Start_Time = "";
										String End_Time = "";
										QMSServiceEntry.Service_List_Type eService_List_Type = QMSServiceEntry.Service_List_Type.UnMappedServiceList;
										NodeList ServiceInfoNode = ServiceNodeList.item(i).getChildNodes();
										for(int j = 0; j < ServiceInfoNode.getLength(); j++)
										{
											String localName = ServiceInfoNode.item(j).getNodeName();
											String localValue = ServiceInfoNode.item(j).getFirstChild().getNodeValue();
											if(localName.compareTo("Area_ID") == 0)
											{
												Area_ID = Integer.parseInt(localValue);
											}
											else if(localName.compareTo("V8Details_ID") == 0)
											{
												V8Details_ID = Integer.parseInt(localValue);
											}
											else if(localName.compareTo("Service_ID") == 0)
											{
												Service_ID = Integer.parseInt(localValue);
											}
											else if(localName.compareTo("Service_Name_CH") == 0)
											{
												Service_Name_CH = localValue;
											}
											else if(localName.compareTo("Service_Name_EN") == 0)
											{
												Service_Name_EN = localValue;
											}
											else if(localName.compareTo("Sequence_No") == 0)
											{
												Sequence_No = Integer.parseInt(localValue);
											}
											else if(localName.compareTo("Available_On_Kiosk") == 0)
											{
												Available_On_Kiosk = Boolean.parseBoolean(localValue);
											}
											else if(localName.compareTo("QMS_Service_ID") == 0)
											{
												QMS_Service_ID = Integer.parseInt(localValue);
											}
											else if(localName.compareTo("QMS_Service_Name") == 0)
											{
												QMS_Service_Name = localValue;
											}
											else if(localName.compareTo("SMS_Enabled") == 0)
											{
												SMS_Enabled = Boolean.parseBoolean(localValue);
											}
											else if(localName.compareTo("Start_Time") == 0)
											{
												Start_Time = localValue;
											}
											else if(localName.compareTo("End_Time") == 0)
											{
												End_Time = localValue;
											}
											else if(localName.compareTo("eService_List_Type") == 0)
											{
												if(localValue.compareTo("MainServiceList") == 0)
													eService_List_Type = QMSServiceEntry.Service_List_Type.MainServiceList;
												else if(localValue.compareTo("MissQServiceList") == 0)
													eService_List_Type = QMSServiceEntry.Service_List_Type.MissQServiceList;
												else if(localValue.compareTo("UnMappedServiceList") == 0)
													eService_List_Type = QMSServiceEntry.Service_List_Type.UnMappedServiceList;
											}
										}

										QMSServiceEntry oEntry = new QMSServiceEntry(V8Details_ID, Area_ID, Service_ID, Service_Name_CH, Service_Name_EN, QMS_Service_ID, QMS_Service_Name, Sequence_No, Available_On_Kiosk, SMS_Enabled, Start_Time, End_Time, eService_List_Type);
										listServices.add(oEntry);
									}
								}
								else
								{
									// ResultDescription
									//ResultNode.item(1).getNodeValue()
								}
							}
						}
					}
				}
			}
		}
		catch (Exception e)
		{
			e.printStackTrace();
		}
		return listServices;
	}

	public List<QMSTicketTemplateEntry> GetTicketTemplate(Setup_Type eSetup_Type, String ServerIP)
	{
		List<QMSTicketTemplateEntry> result = null;
		if(eSetup_Type == Setup_Type.DBS)
		{
			result = new ArrayList<QMSTicketTemplateEntry>();
			QMSTicketTemplateEntry tpl = getTicketTemplate(DBS_URL_V8, ServerIP);
			if (tpl != null) {
				result.add(tpl);
			}
			//return getTicketTemplate(DBS_URL_V8, ServerIP);
		}
		else if(eSetup_Type == Setup_Type.REP)
		{
			result = GetTicketTemplateList(REP_URL_V8, ServerIP);
			//return getTicketTemplate(REP_URL_V8, ServerIP);
		}
		else if(eSetup_Type == Setup_Type.LAB)
		{
			result = GetTicketTemplateList(REP_URL_V8, ServerIP);
			//return getTicketTemplate(LAB_URL_V8, ServerIP);
		}
		else {
			result = GetTicketTemplateList(EVAQ_URL_V8, ServerIP);
		}

		//return getTicketTemplate(EVAQ_URL_V8, ServerIP);

		return result;
	}

    // to be removed
	public List<QMSTicketTemplateEntry> GetTicketTemplateList (String SetupURL, String ServerIP) {

		List<QMSTicketTemplateEntry> result = new ArrayList<QMSTicketTemplateEntry>();

		try
		{
			DefaultHttpClient httpClient = new DefaultHttpClient();
			String FullURL = String.format(SetupURL, ServerIP);
			URI uri = new URI(FullURL + "TicketMgrRest.svc/GetAllTemplateByIPAddress");

			//URI uri = new URI(FullURL + "ServiceV8Mgr.svc/GetTicketTemplate");
			Logger.DebugLog(String.format("In GetTicketTemplateList: %s, %s!", ServerIP, uri));

			HttpGet httpget = new HttpGet(uri);
			httpget.setHeader("Accept", "application/xml");
			httpget.setHeader("Content-type", "application/json; charset=utf-8");

			HttpResponse response = httpClient.execute(httpget);
			HttpEntity responseEntity = response.getEntity();
			if(responseEntity instanceof HttpEntity)
			{
				String xmlRecords = EntityUtils.toString(responseEntity);
				if(xmlRecords instanceof String)
				{
					DocumentBuilderFactory factory = DocumentBuilderFactory.newInstance();
					DocumentBuilder builder = factory.newDocumentBuilder();
					Document xmlDoc = builder.parse(new InputSource(new StringReader(xmlRecords)));
					if(xmlDoc != null)
					{
						NodeList TopNode = xmlDoc.getChildNodes();
						if(TopNode != null)
						{
							NodeList ResultNode = TopNode.item(0).getChildNodes();
							if(ResultNode != null)
							{
								String ResultCode = ResultNode.item(0).getChildNodes().item(0).getNodeValue();
								if(ResultCode instanceof String && ResultCode.compareTo("1") == 0)
								{
									NodeList oTemplateInfo = ResultNode.item(2).getChildNodes();
									int len = oTemplateInfo.getLength();
									for(int j = 0; j < len; j++) // TemplateList
									{
										Integer TemplateId = 0;
										Integer AreaId = 1;
										String SmsTemplate = "";
										String NonSmsTemplate = "";

										NodeList childNode = oTemplateInfo.item(j).getChildNodes();
										int childLen = childNode.getLength();
										for (int i = 0; i < childLen; i++)
										{
											String localName = childNode.item(i).getNodeName();
											String localValue = childNode.item(i).getFirstChild().getNodeValue();

											if(localName.compareTo("TemplateId") == 0)
											{
												TemplateId = Integer.parseInt(localValue);
											}
											else if(localName.compareTo("AreaId") == 0)
											{
												AreaId = Integer.parseInt(localValue);
											}
											else if(localName.compareTo("SmsTemplate") == 0)
											{
												SmsTemplate = localValue;
											}
											else if(localName.compareTo("NonSmsTemplate") == 0)
											{
												NonSmsTemplate = localValue;
											}
										}

                                        result.add(new QMSTicketTemplateEntry(TemplateId, SmsTemplate, NonSmsTemplate, AreaId));

									}
								}
							}
						}
					}
				}
			}
		}
		catch(Exception ex)
		{
			ex.printStackTrace();
		}

		return result;
	}

	private QMSTicketTemplateEntry getTicketTemplate(String SetupURL, String ServerIP)
	{
		QMSTicketTemplateEntry oQMSTicketTemplateEntry = null;
		try
		{
			DefaultHttpClient httpClient = new DefaultHttpClient();

			String FullURL = String.format(SetupURL, ServerIP);

			URI uri = new URI(FullURL + "TemplateMgrRest.svc/GetTicketTemplate");

			Logger.DebugLog(String.format("In GetTicketTemplate: %s, %s!", ServerIP, uri));

			HttpGet httpget = new HttpGet(uri);
			httpget.setHeader("Accept", "application/xml");
			httpget.setHeader("Content-type", "application/json; charset=utf-8");

			HttpResponse response = httpClient.execute(httpget);
			HttpEntity responseEntity = response.getEntity();
			if(responseEntity instanceof HttpEntity)
			{
				String xmlRecords = EntityUtils.toString(responseEntity);
				if(xmlRecords instanceof String)
				{
					DocumentBuilderFactory factory = DocumentBuilderFactory.newInstance();
					DocumentBuilder builder = factory.newDocumentBuilder();
					Document xmlDoc = builder.parse(new InputSource(new StringReader(xmlRecords)));
					if(xmlDoc != null)
					{
						NodeList TopNode = xmlDoc.getChildNodes();
						if(TopNode != null)
						{
							NodeList ResultNode = TopNode.item(0).getChildNodes();
							if(ResultNode != null)
							{
								// ResultCode
								String ResultCode = ResultNode.item(0).getChildNodes().item(0).getNodeValue();
								if(ResultCode instanceof String)
								{

								}
								if(ResultCode.compareTo("1") == 0) {
									Integer Template_ID = 0;
									String SMS_Template = "";
									String Non_SMS_Template = "";

									NodeList oTemplateInfo = ResultNode.item(2).getChildNodes();
									for(int j = 0; j < oTemplateInfo.getLength(); j++)
									{
										String localName = oTemplateInfo.item(j).getNodeName();
										String localValue = oTemplateInfo.item(j).getFirstChild().getNodeValue();
										if(localName.compareTo("Template_ID") == 0)
										{
											Template_ID = Integer.parseInt(localValue);
										}
										else if(localName.compareTo("SMS_Template") == 0)
										{
											SMS_Template = localValue;
										}
										else if(localName.compareTo("Non_SMS_Template") == 0)
										{
											Non_SMS_Template = localValue;
										}
									}

									oQMSTicketTemplateEntry = new QMSTicketTemplateEntry(Template_ID, SMS_Template, Non_SMS_Template);
								}
								else
								{
									// ResultDescription
									//ResultNode.item(1).getNodeValue()
								}
							}
						}
					}
				}
			}
		}
		catch (Exception e)
		{
			e.printStackTrace();
		}
		return oQMSTicketTemplateEntry;
	}

	public List<DashboardByServiceEntry> GetDashboardByServices(String ServerIP)
	{
		List<DashboardByServiceEntry> listDashboardByServiceEntry = new ArrayList<>();

		// Create request
		SoapObject request = new SoapObject(DBS_NAMESPACE, "DashboardByServices");

		// Create envelope
		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
		envelope.dotNet = true;

		// Set output SOAP object
		envelope.setOutputSoapObject(request);

		String FullURL = String.format(DBS_URL, ServerIP);

		// Create HTTP call object
		HttpTransportSE androidHttpTransport = new HttpTransportSE(FullURL);

		try
		{
			// Invoke web service
			androidHttpTransport.call(DBS_SOAP_ACTION + "DashboardByServices", envelope);

			Object resTop = envelope.getResponse();
			if(resTop instanceof  SoapObject)
			{
				SoapObject responseTop = (SoapObject) resTop;
				int iEntryCount = responseTop.getPropertyCount();
				if(iEntryCount > 0)
				{
					for(int i=0; i < iEntryCount; i++)
					{
						Object resEntry = responseTop.getProperty(i);
						if(resEntry instanceof SoapObject)
						{
							SoapObject responseEntry = (SoapObject) resEntry;
							int iItemCount = responseEntry.getPropertyCount();
							if(iItemCount == 9)
							{
								Integer ServiceID = 0;
								String ServiceDescription = "";
								Integer PendingQueue = 0;
								String LastCallQ = "";
								Integer CountersOpened = 0;
								Integer AvgWaitTime = 0;
								Integer LongestWaitTime = 0;
								Integer AvgServiceTime = 0;
								Integer LongestServiceTime = 0;

								Object resItem = responseEntry.getProperty(0);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									ServiceID = Integer.parseInt(responseItem.toString());
								}

								resItem = responseEntry.getProperty(1);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									ServiceDescription = responseItem.toString();
								}

								resItem = responseEntry.getProperty(2);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									PendingQueue = Integer.parseInt(responseItem.toString());
								}

								resItem = responseEntry.getProperty(3);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									LastCallQ = responseItem.toString();
								}

								resItem = responseEntry.getProperty(4);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									CountersOpened = Integer.parseInt(responseItem.toString());
								}

								resItem = responseEntry.getProperty(5);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									AvgWaitTime = Integer.parseInt(responseItem.toString());
								}

								resItem = responseEntry.getProperty(6);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									LongestWaitTime = Integer.parseInt(responseItem.toString());
								}

								resItem = responseEntry.getProperty(7);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									AvgServiceTime = Integer.parseInt(responseItem.toString());
								}

								resItem = responseEntry.getProperty(8);
								if (resItem instanceof SoapPrimitive)
								{
									SoapPrimitive responseItem = (SoapPrimitive) resItem;
									LongestServiceTime = Integer.parseInt(responseItem.toString());
								}

								DashboardByServiceEntry oEntry = new DashboardByServiceEntry(ServiceID, ServiceDescription, PendingQueue, LastCallQ, CountersOpened, AvgWaitTime, LongestWaitTime, AvgServiceTime, LongestServiceTime);
								listDashboardByServiceEntry.add(oEntry);
							}
						}
					}
				}
			}
		}
		catch (Exception e)
		{
			e.printStackTrace();
		}

		return listDashboardByServiceEntry;
	}

}