import { RouteObject, Navigate } from "react-router";
import AppointmentLayout from "../layouts/AppointmentLayout";
import AppointmentDashboard from "../pages/Appointment/pages/AppointmentDashboard";
import AppointmentLandingPage from "../pages/Appointment/pages/AppointmentLandingPage";
import MakeAppointment from "../pages/Appointment/pages/MakeAppointment";
import SelectServices from "../pages/Appointment/pages/SelectServices";
import ConfirmAppointment from "../pages/Appointment/pages/ConfirmAppointment";
import ManageAppointment from "../pages/Appointment/pages/ManageAppoinntment";
import ViewConfirmAppointment from "../pages/Appointment/pages/ViewAppointmentConfirmation";
import EditSelectServices from "../pages/EditAppointment/SelectServices";
import MakeEditAppointment from "../pages/EditAppointment/MakeAppointment";
import ConfirmEditAppointment from "../pages/EditAppointment/ConfirmAppointment";

const routes: RouteObject[] = [
    { path: '*', element: <Navigate to="/Appointment" /> },
    {
        path: "/Appointment",
        element: <AppointmentLayout />,
        children: [
        { index: true, 
            element: <Navigate to="LandingPage" replace />
        },
        {
            path:"LandingPage",
            element:<AppointmentLandingPage/>,
        },

        {
            path:"Dashboard",
            element:<AppointmentDashboard/>,
        },

        {
            path:"Make",
            element:<MakeAppointment/>
        },
        
        {
            path:"Select-Service",
            element:<SelectServices/>
        },

        {
            path:"Confirm-Appointment",
            element:<ConfirmAppointment/>
        },

        {
            path:"Edit-Appointment",
            element:<EditSelectServices/>
        },

        {
            path:"Edit-Make",
            element:<MakeEditAppointment/>
        },

        {
            path:"Confirm-Edit-Appointment",
            element:<ConfirmEditAppointment/>
        },

        {
            path:"Manage-Appointment",
            element:<ManageAppointment/>
        },

        {
            path:"View-Confirmed-Appointment",
            element: <ViewConfirmAppointment/>
        }

        ]
    },
];

export default routes;      