package com.evantek.util;

public class EntryItem implements Item {

	public final Integer position;
	public final String title;
	public final String subtitle1;
	public final String subtitle2;
	public final String subtitle3;
	public final String subtitle4;
    public final String Guid;
    public String subtitle5;
	public String txtETA;

	public EntryItem(Integer position, String title, String guid) {

		this.position = position;
		this.title = title;
        this.Guid = guid;
        this.subtitle1 = null;
		this.subtitle2 = null;
		this.subtitle3 = null;
		this.subtitle4 = null;
		this.subtitle5 = null;
		this.txtETA = "NA";
	}
	
	public EntryItem(Integer position, String title, String subtitle1, String subtitle2, String subtitle3, String subtitle4, String guid, String subtitle5) {

		this.position = position;
		this.title = title;
		this.subtitle1 = subtitle1;
		this.subtitle2 = subtitle2;
		this.subtitle3 = subtitle3;
		this.subtitle4 = subtitle4;
        this.Guid = guid;
        this.subtitle5 = subtitle5;
		this.txtETA = "NA";
	}
	
	@Override
	public boolean isSection() {
		return false;
	}
}
