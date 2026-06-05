import { useState } from "react";
import { Outlet, useNavigate, useLocation } from "react-router-dom";
import { useUserContext } from "../../hooks/useUserContext";
import UserMenu from "../../servicepoints/components/UserMenu";
import { Plus } from "lucide-react";

const Configuration = () => {
  const [isSidebarOpen] = useState(true);
  const [isAddModalOpen, setIsAddModalOpen] = useState(false);
  const { username } = useUserContext();
  const navigate = useNavigate();
  const location = useLocation();

  const navigationItems = [
    {
      id: "configuration",
      label: "Configuration",
      submenu: [
        { label: "Display", path: "display" },
        { label: "Kiosk", path: "kiosk" },
        { label: "Service", path: "service" },
        { label: "Service Point", path: "service-point" },
        { label: "User", path: "user" },
        { label: "Appointment", path: "Appointment-Global" },
        { label: "Appointment Service", path: "Appointment-Service" },
        { label: "Videos", path: "videosmedia" },
        { label: "Images", path: "imagesmedia" },
      ],
    },
  ];

  const getPageTitle = () => {
    const path = location.pathname;
    if (path.includes("service-point")) return "Service Point Configuration";
    if (path.includes("display")) return "Display Configuration";
    if (path.includes("kiosk")) return "Kiosk Configuration";
    if (path.includes("service")) return "Service Configuration";
    if (path.includes("user")) return "User Configuration";
    if (path.includes("Appointment-Global"))
      return "Appointment Configuration (Global)";
    if (path.includes("Appointment-Service"))
      return "Appointment Configuration (Service)";
    if (path.includes("video")) return "Video Upload";
    if (path.includes("images")) return "Images Upload";
    return "Configuration";
  };

  const isActiveRoute = (path: string) => {
    return location.pathname.endsWith(path);
  };

  const shouldShowAddButton = () => {
    const path = location.pathname;
    return (
      !path.includes("Appointment-Global") &&
      !path.includes("Appointment-Service")
    );
  };

  return (
    <div className="flex h-screen bg-gray-50">
      {/* Sidebar */}
      <div
        className={`${isSidebarOpen ? "w-64" : "w-0"} bg-white border-r border-gray-200 transition-all duration-300 overflow-hidden`}
      >
        <div className="flex items-center justify-center h-20 border-b border-gray-200 px-10">
          <img src="/images/logo.svg" alt="Logo" />
        </div>

        <nav className="py-4 space-y-1">
          {navigationItems.map((item) => (
            <div key={item.id}>
              {/* Top-level item */}
              <div className="px-4 py-3 font-sm text-black">{item.label}</div>

              {/* Submenu */}
              {item.submenu && (
                <div className="px-2 space-y-1">
                  {item.submenu.map((subItem) => {
                    const isActive = isActiveRoute(subItem.path);

                    return (
                      <button
                        key={subItem.path}
                        onClick={() => navigate(subItem.path)}
                        className={`w-full flex items-center px-3 py-2 text-left rounded-md transition-colors cursor-pointer text-sm ${
                          isActive
                            ? "bg-primary  text-white"
                            : "text-gray-700 hover:bg-gray-100"
                        }`}
                      >
                        {subItem.label}
                      </button>
                    );
                  })}
                </div>
              )}
            </div>
          ))}
        </nav>
      </div>

      {/* Main Content */}
      <div className="flex-1 flex flex-col">
        {/* Header */}
        <header className="bg-white border-b border-gray-200 px-3 py-2">
          <div className="flex flex-col gap-2">
            <div className="flex justify-end">
              <UserMenu username={username} />
            </div>

            <hr className="border-t border-gray-300" />

            <div className="flex items-center justify-between">
              <h1 className="text-2xl font-semibold leading-tight py-1">
                {getPageTitle()}
              </h1>

              {shouldShowAddButton() && (
                <button
                  onClick={() => setIsAddModalOpen(true)}
                  className="w-9 h-9 rounded-full bg-primary text-white hover:blue-900 flex items-center justify-center cursor-pointer"
                >
                  <Plus size={18} />
                </button>
              )}
            </div>
          </div>
        </header>

        {/* Content Area - React Router Outlet */}
        <main className="flex-1 overflow-auto">
          <Outlet context={{ isAddModalOpen, setIsAddModalOpen }} />
        </main>

        {/* Footer */}
        <footer className="bg-white border-t border-gray-200 px-6 py-3">
          <p className="text-sm text-gray-600">© All Rights Reserved</p>
        </footer>
      </div>
    </div>
  );
};

export default Configuration;
