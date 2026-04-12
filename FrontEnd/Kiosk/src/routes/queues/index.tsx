import KioskHome from "../../pages/Kiosk/kiosk/KioskHome";
import CreateQueuePage from "../../pages/Kiosk/kiosk/CreateQueuePage";
import KioskSignIn from "../../pages/Kiosk/kiosk/KioskSignIn";
import WalkInService from "../../pages/Kiosk/kiosk/WalkInService";

export const queues = [
    { path: "/", 
        element: <KioskSignIn /> 
    },
    {
        path: "/kioskhome",
        element: <KioskHome />,   //
    },
    {
        path: "/walkinservice",
        element: <WalkInService />,   //
    },
    {
        path: "/create",
        element: <CreateQueuePage />,
    },
    
];