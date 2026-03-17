import UserModuleListPage from "../../pages/servicepoints/UserModuleList";

import ServicePoint2 from "../../pages/servicepoints/ServicepointV2";
import StoreQueue from "../../pages/servicepoints/services/StoreQueue";
import MissQueue from "../../pages/servicepoints/services/MissQueue";
import EndedQueue from "../../pages/servicepoints/services/EndedQueue";
import Configuration from "../../pages/superAdminConfiguration/layout/BaseLayout";
import ServicePointTable from "../../pages/superAdminConfiguration/pages/ServicePointConfig";
import ServiceTable from "../../pages/superAdminConfiguration/pages/ServiceConfig";
import { Navigate } from "react-router-dom";
import KioskTable from "../../pages/superAdminConfiguration/pages/KioskConfig";
import DisplayTable from "../../pages/superAdminConfiguration/pages/DisplayConfig";
import UserTable from "../../pages/superAdminConfiguration/pages/UserConfig";
import SearchQueue from "../../pages/servicepoints/services/SearchQueue";
import ReportLayout from "../../pages/Report/layout/BaseLayout";
import QueuesByServiceReport from "../../pages/Report/layout/pages/QueuesByServiceReport";
import QueuesByServicePointReport from "../../pages/Report/layout/pages/QueuesByServicePointReport";
import QueuesByUserReport from "../../pages/Report/layout/pages/QueuesByUserReport";
import QueuesByDateReport from "../../pages/Report/layout/pages/QueuesByDateReport";
import QueueAuditReport from "../../pages/Report/layout/pages/QueueAuditReport";
import ServicePointLayout from "../../layouts/ServicePointLayout";
import GreeterTakeQ from "../../pages/Greeter/pages/GreeterTakeQ";
import GreeterConfiguration from "../../pages/Greeter/layout/BaseLayout";
import QueueTable from "../../pages/Greeter/pages/QueueTable";
import DisplayLayout from "../../layouts/DisplayLayout";
import ResetUserPassword from "../../pages/servicepoints/ResetUserPassword";
import AppointmentConfig from "../../pages/superAdminConfiguration/pages/AppointmentConfig";
import AppointmentServiceConfig from "../../pages/superAdminConfiguration/pages/AppointmentService";
import AppointmentReport from "../../pages/Report/layout/pages/AppointmentReport";

export const queues = [
    {
        path: "/configuration",
        element: <Configuration/>,
        children: [
            {
                index: true,
                element: <Navigate to="display" replace />
            },
            
            {
                path: "display",
                element: <DisplayTable/>
            },
            {
                path: "kiosk",
                element: <KioskTable/>
            },
            {
                path: "service",
                element: <ServiceTable/>
            },
            {
                path: "service-point",
                element: <ServicePointTable/>
            },
            {
                path: "user",
                element: <UserTable/>
            },
            {
                path: "Appointment-Global",
                element: <AppointmentConfig/>
            },

            {
                path: "Appointment-Service",
                element: <AppointmentServiceConfig/>
            }
            
        ]
    },
    {
        path:"/select-module",
        element:<UserModuleListPage/>,
    },
    
    {
        path: "/servicepoint",
        element: <ServicePointLayout />,
        children: [
            { index: true, element: <ServicePoint2 /> },
            { path: "stored", element: <StoreQueue /> },
            { path: "missed", element: <MissQueue /> },
            { path: "ended", element: <EndedQueue /> },
            { path: "SearchQueue", element: <SearchQueue /> },
        ]
    },
 
    {
        path:"/report",
        element:<ReportLayout/>,
        children: [
            {
                index: true,
                element: <Navigate to="queueaudits" replace />
            },
            {
                path: "queueaudits",
                element: <QueueAuditReport/>
            },
            {
                path: "queuesbyservice",
                element: <QueuesByServiceReport/>
            },
            {
                path: "queuesbyservicepoint",
                element: <QueuesByServicePointReport/>
            },
            {
                path: "queuesbyuser",
                element: <QueuesByUserReport/>
            },
            {
                path: "queuesbydate",
                element: <QueuesByDateReport/>
            },
            {
                path: "appointmentreport",
                element: <AppointmentReport/>
            }
        ]
    },

    {
     path: "reset-password",
     element: <ResetUserPassword/>   
    },

    {
    path: "/greeter",
    element: <DisplayLayout/>,
    children: [
        {
            index: true,
            element: <Navigate to="take-queue" replace />
        },
        {
            path: "/greeter",
            element: <GreeterConfiguration/>,
            children: [
                {
                    path: "take-queue",
                    element: <GreeterTakeQ/>
                }, 
                {
                    path: "queue-list",
                    element: <QueueTable/>
                }
            ]
        }
    ]
}


];