
import DisplayTv from "../../pages/Display/DisplayTv";

import VideoUploader from "../../pages/Display/AdminUploadVideo/UploadVideo";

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
        path:"/UploadVideo",
        element:<VideoUploader/>,
    },

 
     {
        path:"/DisplayHome",
        element:<DisplaySignin/>,
        
    },
  
      
   


    
];