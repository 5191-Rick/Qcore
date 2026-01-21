import { Navigate } from "react-router";
import AppointmentLayout from "../../layouts/AppointmentLayout";
import AppointmentDashboard from "../../pages/Appointment/pages/AppointmentDashboard";
import AppointmentLandingPage from "../../pages/Appointment/pages/AppointmentLandingPage";
import MakeAppointment from "../../pages/Appointment/pages/MakeAppointment";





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
      }
    ]
  },

];