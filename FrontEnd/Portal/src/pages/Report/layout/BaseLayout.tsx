import { useState } from "react";
import { Outlet, useNavigate, useLocation } from "react-router-dom";
import { useUserContext } from "../../hooks/useUserContext";
import UserMenu from "../../servicepoints/components/UserMenu";

const ReportLayout = () => {
  const [isSidebarOpen] = useState(true);
  const { username } = useUserContext();
  const navigate = useNavigate();
  const location = useLocation();

  const navigationItems = [
    {
      id: "queues",
      label: "Queue Report",
      submenu: [
        { label: "Audits", path: "queueaudits" },
        { label: "By Service", path: "queuesbyservice" },
        { label: "By Service Point", path: "queuesbyservicepoint" },
        { label: "By User", path: "queuesbyuser" },
        { label: "By Date", path: "queuesbydate" },
      ],
    },
    {
      id: "appointments",
      label: "Appointment Report",
      submenu: [{ label: "Appointment Report", path: "appointmentreport" }],
    },
    //{ id: 'dashboard', label: 'Dashboard', path: '/dashboard' },
  ];

  const getPageTitle = () => {
    const path = location.pathname;
    if (path.includes("queueaudits")) return "Queue Audits";
    if (path.includes("queuesbyservicepoint"))
      return "Queue Report (By Service Point)";
    if (path.includes("queuesbydate")) return "Queue Report (By Date)";
    if (path.includes("queuesbyservice")) return "Queue Report (By Service)";
    if (path.includes("queuesbyuser")) return "Queue Report (By User)";
    if (path.includes("appointmentreport")) return "Appointment Report";
    return "Add a page title for this path!";
  };

  const isActiveRoute = (path: string) => {
    return location.pathname.endsWith(path);
  };

  return (
    <div className="flex h-screen bg-gray-50">
      {/* Sidebar */}
      <div
        className={`${isSidebarOpen ? "w-64" : "w-0"} bg-white border-r border-gray-200 transition-all duration-300 overflow-hidden`}
      >
        <div className="flex items-center justify-center h-20 border-b border-gray-200 px-10">
          <img src="/images/uob_logo.svg" alt="Logo" />
        </div>

        <nav className="py-4 space-y-2">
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
                            ? "bg-primary text-white"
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
            </div>
          </div>
        </header>

        {/* Content Area - React Router Outlet */}
        <main className="flex-1 overflow-auto">
          <Outlet />
        </main>

        {/* Footer */}
        <footer className="bg-white border-t border-gray-200 px-6 py-3">
          <p className="text-sm text-gray-600">© All Rights Reserved</p>
        </footer>
      </div>
    </div>
  );
};

export default ReportLayout;
