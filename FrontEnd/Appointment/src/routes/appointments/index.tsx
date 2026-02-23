import { Navigate } from "react-router";
import AppointmentLayout from "../../layouts/AppointmentLayout";
import AppointmentDashboard from "../../pages/Appointment/pages/AppointmentDashboard";
import AppointmentLandingPage from "../../pages/Appointment/pages/AppointmentLandingPage";
import MakeAppointment from "../../pages/Appointment/pages/MakeAppointment";
import SelectServices from "../../pages/Appointment/pages/SelectServices";
import ConfirmAppointment from "../../pages/Appointment/pages/ConfirmAppointment";
import ManageAppointment from "../../pages/Appointment/pages/ManageAppoinntment";
import ViewConfirmAppointment from "../../pages/Appointment/pages/ViewAppointmentConfirmation";





export const appointments = [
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