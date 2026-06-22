import { RouteObject, Navigate } from "react-router";
//import AuthPage from '../pages/AuthPage';
import LoginPage from "../pages/LoginPage";
import DisplayLayout from "../layouts/DisplayLayout";
import ServicePointLayout from "../layouts/ServicePointLayout";
import GreeterConfiguration from "../pages/Greeter/layout/BaseLayout";
import GreeterTakeQ from "../pages/Greeter/pages/GreeterTakeQ";
import ReportLayout from "../pages/Report/layout/BaseLayout";
import AppointmentReport from "../pages/Report/layout/pages/AppointmentReport";
import QueueAuditReport from "../pages/Report/layout/pages/QueueAuditReport";
import QueuesByDateReport from "../pages/Report/layout/pages/QueuesByDateReport";
import QueuesByServicePointReport from "../pages/Report/layout/pages/QueuesByServicePointReport";
import QueuesByServiceReport from "../pages/Report/layout/pages/QueuesByServiceReport";
import QueuesByUserReport from "../pages/Report/layout/pages/QueuesByUserReport";
import ResetUserPassword from "../pages/servicepoints/ResetUserPassword";
import ServicePoint2 from "../pages/servicepoints/ServicepointV2";
import EndedQueue from "../pages/servicepoints/services/EndedQueue";
import MissQueue from "../pages/servicepoints/services/MissQueue";
import SearchQueue from "../pages/servicepoints/services/SearchQueue";
import StoreQueue from "../pages/servicepoints/services/StoreQueue";
import UserModuleListPage from "../pages/servicepoints/UserModuleList";
import Configuration from "../pages/superAdminConfiguration/layout/BaseLayout";
import AppointmentConfig from "../pages/superAdminConfiguration/pages/AppointmentConfig";
import AppointmentServiceConfig from "../pages/superAdminConfiguration/pages/AppointmentService";
import DisplayTable from "../pages/superAdminConfiguration/pages/DisplayConfig";
import KioskTable from "../pages/superAdminConfiguration/pages/KioskConfig";
import ServiceTable from "../pages/superAdminConfiguration/pages/ServiceConfig";
import ServicePointTable from "../pages/superAdminConfiguration/pages/ServicePointConfig";
import UserTable from "../pages/superAdminConfiguration/pages/UserConfig";
import GreeterQueueTable from "../pages/Greeter/pages/GreeterQueueTable";
import VideosMedia from "../pages/superAdminConfiguration/pages/VideosMedia";
import ImagesMedia from "../pages/superAdminConfiguration/pages/ImagesMedia";
const routes: RouteObject[] = [
    { path: '/', element: <Navigate to="/Login" /> },
    { path: '/Login', element: <LoginPage /> },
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
            },
            {
                path: "videosmedia",
                element: <VideosMedia />,
            },

            {
                path: "imagesmedia",
                element: <ImagesMedia />,
            },
            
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
                    element: <GreeterQueueTable/>
                }
            ]
        }
    ]
}
];

export default routes;
