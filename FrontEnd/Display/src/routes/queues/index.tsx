import DisplayTv from "../../pages/Display/DisplayTv"; //Display without video 
import DisplayTvWithVideo from "../../pages/Display/DisplayWithVideo";


import DisplaySignin from "../../pages/Display/DisplayHome";

import DisplayLayout from "../../layouts/DisplayLayout";

export const queues = [
    
     
    {
    path: "/display",
    element: <DisplayLayout />,
    children: [
      { index: true, element: <DisplayTvWithVideo /> } //Switch to "DisplayTv" for no video mode
    ]
  },
 
  
    
 
     {
        path:"/DisplayHome",
        element:<DisplaySignin/>,
        
    },
  
      
   


    
];