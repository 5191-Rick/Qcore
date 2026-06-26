import { RouteObject, Navigate } from "react-router";
import EKioskSignIn from "../pages/Kiosk/e-kiosk/components/eKioskSignIn";
import EKioskQRGenerator from "../pages/Kiosk/e-kiosk/components/eKioskQRGenerator";
import EKioskTakeQueue from "../pages/Kiosk/e-kiosk/components/eKioskTakeQueue";
import Eticket from "../pages/Kiosk/e-kiosk/components/eTicket";
import { ETicketSignalRProvider } from "../context/SignalRContextEkiosk"
import EticketGreeter from "../pages/Kiosk/e-kiosk/components/eTicketGreeter";

const routes: RouteObject[] = [
    { path: '*', element: <Navigate to="/EkioskTablet" /> },
    {
        path:"/EkioskTablet",
        element:<EKioskSignIn/>,
    },

    {
        path:"/eKioskQRGenerator",
        element:<EKioskQRGenerator/>,
    },

    {
        path:"/register",
        element:<EKioskTakeQueue/>,
    },

    {
        path: "/eticket",
        element: (
            <ETicketSignalRProvider>
                <Eticket/>
            </ETicketSignalRProvider>
        ),
    },

        {
        path: "/eticketGreeter",
        element: (
            <ETicketSignalRProvider>
                <EticketGreeter/>
            </ETicketSignalRProvider>
        ),
    },
];

export default routes;      