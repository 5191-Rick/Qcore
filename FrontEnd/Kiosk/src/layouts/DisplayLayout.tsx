import { Outlet } from "react-router-dom";
import { DisplaySignalRProvider } from "../context/SignalRContextDisplay";

const DisplayLayout = () => {
  return (
    <DisplaySignalRProvider>
      <Outlet />
    </DisplaySignalRProvider>
  );
};

export default DisplayLayout;
