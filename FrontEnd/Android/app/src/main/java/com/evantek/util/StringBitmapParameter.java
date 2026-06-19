package com.evantek.util;

public class StringBitmapParameter {
	private String text;
	private int isRightOrLeft;
	private int isSmallOrLarge;

	public StringBitmapParameter(String text) {
		this.text = text;
		this.isRightOrLeft = 101;
		this.isSmallOrLarge = 11;
	}

	public StringBitmapParameter(String text, int isRightOrLeft) {
		this.text = text;
		this.isRightOrLeft = isRightOrLeft;
		this.isSmallOrLarge = 11;
	}

	public StringBitmapParameter(String text, int isRightOrLeft, int isSmallOrLarge) {
		this.text = text;
		this.isRightOrLeft = isRightOrLeft;
		this.isSmallOrLarge = isSmallOrLarge;
	}

	public String getText() {
		return this.text;
	}

	public void setText(String text) {
		this.text = text;
	}

	public int getIsRightOrLeft() {
		return this.isRightOrLeft;
	}

	public void setIsRightOrLeft(int isRightOrLeft) {
		this.isRightOrLeft = isRightOrLeft;
	}

	public int getIsSmallOrLarge() {
		return this.isSmallOrLarge;
	}

	public void setIsSmallOrLarge(int isSmallOrLarge) {
		this.isSmallOrLarge = isSmallOrLarge;
	}
}
