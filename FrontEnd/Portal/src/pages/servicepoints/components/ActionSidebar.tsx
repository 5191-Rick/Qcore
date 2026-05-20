import React from "react";
import { useNavigate } from "react-router-dom";

interface SidebarItem {
  id: string;
  label: string;
  count?: number | null;
  path?: string;
  isHeader?: boolean;
}

interface ActionSidebarProps {
  activeTab: "Active" | "Missed" | "Stored" | "Ended" | "Search";
  sidebarItems: SidebarItem[];
}

const ActionSidebar: React.FC<ActionSidebarProps> = ({
  activeTab,
  sidebarItems,
}) => {
  const navigate = useNavigate();

  return (
    <div className="w-64 bg-white border-r border-gray-200">
      <div className="flex items-center justify-center h-20 border-b border-gray-200 px-10">
        <img src="/images/uob_logo.svg" />
      </div>

      <div className="p-4">
        {/* <div className="flex justify-center items-center gap-2 mb-6">
          <span className="font-bold text-lg">Action tab</span>
        </div> */}

        <nav className="space-y-1">
          {sidebarItems.map((item) => {
            if (item.isHeader) {
              return (
                <div
                  key={item.id}
                  className="px-3 py-1 font-bold text-black text-lg cursor-default"
                >
                  {item.label}
                </div>
              );
            }
            return (
              <button
                key={item.id}
                onClick={() => item.path && navigate(item.path)}
                className={`w-full flex items-center justify-between px-3 py-2 text-left rounded-md transition-colors ${
                  item.id === activeTab
                    ? "bg-primary text-white"
                    : "text-gray-700 hover:bg-gray-100"
                }`}
              >
                <span>{item.label}</span>
                {item.count !== null && (
                  <span
                    className={`text-sm px-2 py-0.5 rounded-full ${
                      item.id === activeTab ? "bg-gray-400" : "bg-gray-200"
                    }`}
                  >
                    {item.count}
                  </span>
                )}
              </button>
            );
          })}
        </nav>
      </div>
    </div>
  );
};

export default ActionSidebar;
