package com.evantek.evaqueue;

import java.util.ArrayList;
import java.util.List;

import com.evantek.api.QService;
import com.evantek.util.QMSServiceEntry;
import com.evantek.util.EntryItem;
import com.evantek.util.Item;

//queue list
public class Common {


	public int Layer;
	//ArrayList<Item> serviceItems = new ArrayList<Item>();
	//ArrayList<Item> branchItems = new ArrayList<Item>();

	List<QMSServiceEntry> QMSMainServicesList = null;
	List<QMSServiceEntry> QMSMissQServicesList = null;
	List<QMSServiceEntry> QMSUnMappedServicesList = null;
	List<QService> services  =null;
//-----aws-----------------------------------------------------------------------------------

	public List<QService> getServices(){
		return services;
	}
	public void setServices(List<QService> listServices){
		if(listServices!=null){
			services = new ArrayList<QService>();
			for(QService item : listServices){
				services.add(item);
			}
		}
	}

//------------------------------------------------------------------------------------------------------------
public List<QMSServiceEntry> getQMSMainServiceItems() {
	return QMSMainServicesList;
}
	public void setQMSServiceItems(List<QMSServiceEntry> listServices) {


		if(listServices != null) {
			QMSMainServicesList = new ArrayList<>();
			QMSMissQServicesList = new ArrayList<>();
			QMSUnMappedServicesList = new ArrayList<>();

			for (int i = 0; i < listServices.size(); i++) {
				QMSServiceEntry oItem = listServices.get(i);
				if(oItem.eService_List_Type == QMSServiceEntry.Service_List_Type.MainServiceList)
					QMSMainServicesList.add(oItem);
				else if(oItem.eService_List_Type == QMSServiceEntry.Service_List_Type.MissQServiceList)
					QMSMissQServicesList.add(oItem);
				else if(oItem.eService_List_Type == QMSServiceEntry.Service_List_Type.UnMappedServiceList)
					QMSUnMappedServicesList.add(oItem);
			}
		}


    }


	public ArrayList<Item> getQMSMainMenuServiceItems()
	{
		ArrayList<Item> MenuServiceItems = new ArrayList<Item>();
		if(QMSMainServicesList != null) {
			for (int i = 0; i < QMSMainServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSMainServicesList.get(i);
				MenuServiceItems.add(new EntryItem(i, oItem.Service_Name_EN, oItem.Service_Name_EN));
			}
		}
		return MenuServiceItems;
	}


	public QMSServiceEntry getSelectedQMSMainServiceItem(int position) {
		return QMSMainServicesList.get(position);
	}

	public ArrayList<Item> getMainMenuByLanguage(boolean LanguageIsEnglish)
	{
		ArrayList<Item> MenuServiceItems = new ArrayList<Item>();
		if(QMSMainServicesList != null) {
			for (int i = 0; i < QMSMainServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSMainServicesList.get(i);
				if (LanguageIsEnglish == true)
					MenuServiceItems.add(new EntryItem(i, oItem.Service_Name_EN, oItem.Service_Name_EN));
				else
					MenuServiceItems.add(new EntryItem(i, oItem.Service_Name_CH, oItem.Service_Name_CH));
			}
		}
		return MenuServiceItems;
	}

	public List<QMSServiceEntry> getQMSMissQServiceItems() {
		return QMSMissQServicesList;
	}

	public QMSServiceEntry getSelectedQMSMissQServiceItem(int position) {
		return QMSMissQServicesList.get(position);
	}

	public ArrayList<Item> getMissQMenuByLanguage(boolean LanguageIsEnglish)
	{
		ArrayList<Item> MenuServiceItems = new ArrayList<Item>();
		if(QMSMissQServicesList != null) {
			for (int i = 0; i < QMSMissQServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSMissQServicesList.get(i);
				if (LanguageIsEnglish == true)
					MenuServiceItems.add(new EntryItem(i, oItem.Service_Name_EN, oItem.Service_Name_EN));
				else
					MenuServiceItems.add(new EntryItem(i, oItem.Service_Name_CH, oItem.Service_Name_CH));
			}
		}
		return MenuServiceItems;
	}

	// get service by serviceID
	public QMSServiceEntry getQMSServiceItem(String ServiceID)
	{
		int iServiceID = Integer.parseInt(ServiceID);
		if(QMSMainServicesList != null) {
			for (int i = 0; i < QMSMainServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSMainServicesList.get(i);
				if(oItem.QMS_Service_ID == iServiceID)
				{
					return oItem;
				}
			}
		}

		if(QMSMissQServicesList != null) {
			for (int i = 0; i < QMSMissQServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSMissQServicesList.get(i);
				if(oItem.QMS_Service_ID == iServiceID)
				{
					return oItem;
				}
			}
		}

		if(QMSUnMappedServicesList != null) {
			for (int i = 0; i < QMSUnMappedServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSUnMappedServicesList.get(i);
				if(oItem.QMS_Service_ID == iServiceID)
				{
					return oItem;
				}
			}
		}

		return null;
	}

	// 20181010 MT: Added to support Multiple Areas
	// get service by serviceID and AreaId
	public QMSServiceEntry getQMSServiceItem(String ServiceID, int AreaId)
	{
		int iServiceID = Integer.parseInt(ServiceID);
		if(QMSMainServicesList != null) {
			for (int i = 0; i < QMSMainServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSMainServicesList.get(i);
				if(oItem.QMS_Service_ID == iServiceID && oItem.Area_ID == AreaId)
				{
					return oItem;
				}
			}
		}

		if(QMSMissQServicesList != null) {
			for (int i = 0; i < QMSMissQServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSMissQServicesList.get(i);
				if(oItem.QMS_Service_ID == iServiceID && oItem.Area_ID == AreaId)
				{
					return oItem;
				}
			}
		}

		if(QMSUnMappedServicesList != null) {
			for (int i = 0; i < QMSUnMappedServicesList.size(); i++) {
				QMSServiceEntry oItem = QMSUnMappedServicesList.get(i);
				if(oItem.QMS_Service_ID == iServiceID && oItem.Area_ID == AreaId)
				{
					return oItem;
				}
			}
		}

		return null;
	}
}
