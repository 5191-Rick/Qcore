import "primereact/resources/themes/lara-light-cyan/theme.css"; // Theme -style mode
import "primereact/resources/primereact.min.css";               // Core styles
import "primeicons/primeicons.css";                             // Icons
import { PrimeReactProvider } from 'primereact/api'; //for unstyled mode  
import {
  createBrowserRouter,
  RouterProvider,
} from 'react-router-dom'; // Note: use 'react-router-dom' in browser apps
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import routes from './routes';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
//initialise tanstack
const queryClient = new QueryClient();

const router = createBrowserRouter(routes);

//what does this compoents do
const Provider = () => {
  return (
    <PrimeReactProvider value={{ ripple: true,
     cssTransition:false,  //All these are called "Independent configuration options" we pass into <PrimeReactProvider> 
     appendTo: document.body,             
     styleContainer: document.head,   
     inputStyle: 'filled',               
     unstyled: false, pt:{}      
     }}>
      
    <QueryClientProvider client={queryClient}>
      <RouterProvider router={router} />
        <ToastContainer position="bottom-right" autoClose={3000} hideProgressBar />
    </QueryClientProvider>
  </PrimeReactProvider>
 
  );  
};

export default Provider;

