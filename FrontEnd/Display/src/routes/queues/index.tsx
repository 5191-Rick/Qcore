import DisplayTv from "../../pages/Display/DisplayTv";



import DisplaySignin from "../../pages/Display/DisplayHome";

import DisplayLayout from "../../layouts/DisplayLayout";

export const queues = [
    
     
    {
    path: "/display",
    element: <DisplayLayout />,
    children: [
      { index: true, element: <DisplayTv /> }
    ]
  },
 
  
    
 
     {
        path:"/DisplayHome",
        element:<DisplaySignin/>,
        
    },
  
      
   


    
];