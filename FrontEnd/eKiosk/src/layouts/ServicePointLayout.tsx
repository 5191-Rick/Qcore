import { Outlet } from "react-router-dom";
import { DisplaySignalRProvider } from "../context/SignalRContextDisplay";
import { KioskSignalRProvider } from "../context/SignalRContextKiosk";

const ServicePointLayout = () => {
  return (
    <KioskSignalRProvider>
      <DisplaySignalRProvider>
        <Outlet />
      </DisplaySignalRProvider>
    </KioskSignalRProvider>
  );
};

export default ServicePointLayout;
