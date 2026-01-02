

import EKioskQRGenerator from "../../pages/Kiosk/e-kiosk/components/eKioskQRGenerator";
import EKioskSignIn from "../../pages/Kiosk/e-kiosk/components/eKioskSignIn";
import EKioskTakeQueue from "../../pages/Kiosk/e-kiosk/components/eKioskTakeQueue";
import Eticket from "../../pages/Kiosk/e-kiosk/components/eTicket";
import { ETicketSignalRProvider } from "../../context/SignalRContextEkiosk"
import EticketGreeter from "../../pages/Kiosk/e-kiosk/components/eTicketGreeter";





export const queues = [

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