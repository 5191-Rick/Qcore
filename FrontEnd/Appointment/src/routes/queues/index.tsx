import AppointmentDashboard from "../../pages/Appointment/pages/AppointmentDashboard";
import AppointmentLandingPage from "../../pages/Appointment/pages/AppointmentLandingPage";
import MakeAppointment from "../../pages/Appointment/pages/MakeAppointment";





export const queues = [

  
  {
    path:"/Appointment",
    element:<AppointmentLandingPage/>,
  },

  {
    path:"/Appointment-Dashboard",
    element:<AppointmentDashboard/>,
  },

  {
    path:"/Make-Appointment",
    element:<MakeAppointment/>
  }
];