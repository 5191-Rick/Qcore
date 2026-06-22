package com.evantek.util;

import java.util.ArrayList;

import android.annotation.TargetApi;
import android.content.Context;
import android.graphics.Typeface;
import android.util.TypedValue;
import android.view.Gravity;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.TextView;

import com.evantek.evaqueue.R;

public class EntryAdapter extends ArrayAdapter<Item> {

	private ArrayList<Item> items;
	private LayoutInflater vi;
	private Typeface TitleFont;
	private int iTitleHeight = 25;
	private int iTitleFontSize = 30;
	private int iTitleMaxLines = 2;
	private int iETALblFontSize = 10;
	private int iETATxtFontSize = 30;
	private boolean bShowImage = false;
	// for multi tier

	public EntryAdapter(Context context, ArrayList<Item> items, boolean ShowImage) {
		super(context, 0, items);
		this.items = items;

		int NoOfItems = items.size();

		if(NoOfItems <= 5) {						// FOR 5 Menu Items
			this.iTitleHeight = 157;
			this.iTitleFontSize = 50;
		}
		else if(NoOfItems == 6) {					// FOR 6 Menu Items
			this.iTitleHeight = 129;
			this.iTitleFontSize = 45;
		}
		else if(NoOfItems == 7) {					// FOR 7 Menu Items
			this.iTitleHeight = 108;
			this.iTitleFontSize = 40;
		}
		else if(NoOfItems == 8) {					// FOR 8 Menu Items
			this.iTitleHeight = 94;
			this.iTitleFontSize = 35;
		}
		else if(NoOfItems == 9) {					// FOR 9 Menu Items
			this.iTitleHeight = 81;
			this.iTitleFontSize = 30;
		}
		else if(NoOfItems == 10) {					// FOR 10 Menu Items
			this.iTitleHeight = 72;
			this.iTitleFontSize = 25;
		}
		else if(NoOfItems == 11) {					// FOR 11 Menu Items
			this.iTitleHeight = 64;
			this.iTitleFontSize = 25;
			this.iETATxtFontSize = 25;
			this.iTitleMaxLines = 1;
		}
		else if(NoOfItems >= 12) {					// FOR >12 Menu Items
			this.iTitleHeight = 58;
			this.iTitleFontSize = 25;
			this.iETATxtFontSize = 20;
			this.iTitleMaxLines = 1;
		}
		this.bShowImage = ShowImage;
		this.TitleFont = Typeface.createFromAsset(context.getAssets(), "fonts/AvantGardeITCbyBT-Book.otf");
		vi = (LayoutInflater)context.getSystemService(Context.LAYOUT_INFLATER_SERVICE);
	}

	public void clearAllItems()
	{
		clear();
		notifyDataSetChanged();
	}


	@Override
	public View getView(int position, View convertView, ViewGroup parent) {
		View v = convertView;

		final Item i = items.get(position);
		if (i != null) {
			if(i.isSection()){
				SectionItem si = (SectionItem)i;
				v = vi.inflate(R.layout.list_item_section, null);

				v.setOnClickListener(null);
				v.setOnLongClickListener(null);
				v.setLongClickable(false);

				final TextView sectionView = (TextView) v.findViewById(R.id.list_item_section_text);
				sectionView.setText(si.getTitle());

			}else{
				EntryItem ei = (EntryItem)i;
				v = vi.inflate(R.layout.list_item_entry, null);
				final ImageView image = (ImageView)v.findViewById(R.id.list_item_entry_drawable);
				final LinearLayout title_container = (LinearLayout)v.findViewById(R.id.list_item_entry_title_container);
				final TextView title = (TextView)v.findViewById(R.id.list_item_entry_title);
				final TextView subtitle1 = (TextView)v.findViewById(R.id.list_item_entry_summary1);
				final TextView subtitle2 = (TextView)v.findViewById(R.id.list_item_entry_summary2);
				final TextView subtitle3 = (TextView)v.findViewById(R.id.list_item_entry_summary3);
				final TextView subtitle4 = (TextView)v.findViewById(R.id.list_item_entry_summary4);
				final TextView subtitle5 = (TextView)v.findViewById(R.id.list_item_entry_summary5);

				final LinearLayout etaInfo = (LinearLayout)v.findViewById(R.id.list_item_eta_info);
				final TextView lbleta = (TextView)v.findViewById(R.id.list_item_lbl_eta);
				final TextView txteta = (TextView)v.findViewById(R.id.list_item_eta);


				if(this.bShowImage == true)
				{
					int id = R.drawable.icon_other;
					/*switch(position)
					{
						case 0:
							id = R.drawable.icon_teller_services;
						break;
						case 1:
							id = R.drawable.icon_account_opening;
						break;
						case 2:
							id = R.drawable.icon_investments;
						break;
						case 3:
							id = R.drawable.icon_insurance;
						break;
						case 4:
							id = R.drawable.icon_other;
						break;
					}*/

					image.setImageResource(id);
					etaInfo.setVisibility(View.GONE);
				}
				else
				{
					etaInfo.setVisibility(View.GONE);		// Hiding the ETA
					image.setVisibility(View.GONE);
					etaInfo.setTag(ei);

					if(lbleta != null)
					{
						lbleta.setTypeface(this.TitleFont);
						lbleta.setTextSize(this.iETALblFontSize);
					}
					if(txteta != null)
					{
						txteta.setTypeface(this.TitleFont);
						txteta.setTextSize(this.iETATxtFontSize);
						txteta.setText(ei.txtETA);
					}
				}

                if (title != null && ei.title != null)
                {
                    title.setMaxLines(this.iTitleMaxLines);
                    title.setText(ei.title);
                    title.setTypeface(this.TitleFont, Typeface.BOLD);
                    title.setTextSize(TypedValue.COMPLEX_UNIT_PX, this.iTitleFontSize);

                    ViewGroup.LayoutParams params = title_container.getLayoutParams();
                    params.height = this.iTitleHeight;

                    title.setGravity(Gravity.CENTER_HORIZONTAL | Gravity.CENTER_VERTICAL);
                    title.setTextAlignment(View.TEXT_ALIGNMENT_CENTER);
                }


                if(subtitle1 != null && ei.subtitle1 != null)
				{
					subtitle1.setText(ei.subtitle1);
					subtitle1.setTypeface(this.TitleFont);
					subtitle1.setTextSize(12);
				}
				else if(ei.subtitle1 == null)
				{
					subtitle1.setVisibility(View.GONE);
				}
				if(subtitle2 != null && ei.subtitle2 != null)
				{
					subtitle2.setText(ei.subtitle2);
					subtitle2.setTypeface(this.TitleFont);
				}
				else if(ei.subtitle2 == null)
				{
					subtitle2.setVisibility(View.GONE);
				}
				if(subtitle3 != null && ei.subtitle3 != null)
				{
					subtitle3.setText(ei.subtitle3);
					subtitle3.setTypeface(this.TitleFont);
				}
				else if(ei.subtitle3 == null)
				{
					subtitle3.setVisibility(View.GONE);
				}
				if(subtitle4 != null && ei.subtitle4 != null)
				{
					subtitle4.setText(ei.subtitle4);
					subtitle4.setTypeface(this.TitleFont);
				}
				else if(ei.subtitle4 == null)
				{
					subtitle4.setVisibility(View.GONE);
				}
				if(subtitle5 != null && ei.subtitle5 != null)
				{
					subtitle5.setText(ei.subtitle5);
					subtitle5.setTypeface(this.TitleFont);
					subtitle5.setTextSize(18);
				}
				else if(ei.subtitle5 == null)
				{
					subtitle5.setVisibility(View.GONE);
				}
			}
		}
		return v;
	}

}
