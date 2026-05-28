import { callNextQueueApi, selectCallQueueApi, endQueueApi, missQueueApi, storeQueueApi, ReactivateQueueApi, ReactivateAndCallQueueApi} from '../../../api/queueApi';
import { toast } from 'react-toastify';

export const callNextQueue = async (servicePointGuid: string): Promise<void> => {
  if (!servicePointGuid) 
    return;
  try {
    const callNextQueue = await callNextQueueApi(servicePointGuid);
   
    toast.success(`Queue ${callNextQueue.queueNumber} is now being served`);
  } catch (err) {
    console.error('Error calling next queue:', err);
   
  }
};


//call selected queue. 
export const callSelectedQueue = async (
  servicePointGuid: string | null,
  queueGuid: string
): Promise<void> => {
  if (!servicePointGuid)
     return;

  try {
    const selectCallQueue= await selectCallQueueApi(servicePointGuid,queueGuid);
    
    toast.success(`Queue ${selectCallQueue.queueNumber} is now being served`, { autoClose: 2000 });

  } catch (err) {
    console.error('Error calling selected queue:', err);
    alert('Failed to call selected queue');
  }
};



//End Queue 
export const endQueue= async (
  servicePointGuid: string | null
): Promise<void>=> {

  if (!servicePointGuid)
    return;

try {
  
  const endQueue= await endQueueApi(servicePointGuid);
  toast.success(`Queue ${endQueue.queueNumber} marked as Ended`, { autoClose: 2000});

} catch (error) {
  console.error('Error ending queue:', error);
    alert('Failed to end queue');
}
};



//Miss Queue 
export const missQueue= async (servicePointGuid: string): Promise<void> =>{
    if (!servicePointGuid)
      return;

    try{
         const missedQueue = await missQueueApi(servicePointGuid);

    toast.success(`Queue ${missedQueue.queueNumber} marked as missed`, { autoClose: 2000 });

  } catch (error) {
    toast.error('Failed to mark queue as missed');
    console.error(error);
  }
};


//Store Queue 
export const storeQueue = async(servicePointGuid: string): Promise<void> =>{
    if(!servicePointGuid)
      return;

    try{
      const storeQueue= await storeQueueApi(servicePointGuid);
      toast.success(`Queue ${storeQueue.queueNumber}  marked as stored`,{autoClose: 2000});


    }catch (error){
      toast.error('Failed to mark queue as stored');
      console.error(error);

    }

   
};


//reactivate Queue 
export const reactivateQueue = async (
  servicePointGuid: string | null,
  queueGuid: string
): Promise<void> => {
  if (!servicePointGuid)
     return;

  try {
    const selectCallQueue= await ReactivateQueueApi(servicePointGuid,queueGuid);
    
    toast.success(`Queue ${selectCallQueue.queueNumber} marked as reactivated`, { autoClose: 2000 });

  } catch (err) {
    console.error('Error calling selected queue:', err);
    alert('Failed to reactivate queue');
  }
};

export const reactivateAndCallQueue = async (
  servicePointGuid: string | null,
  queueGuid: string
): Promise<void> => {
  if (!servicePointGuid)
     return;

  try {
    const selectCallQueue= await ReactivateAndCallQueueApi(servicePointGuid,queueGuid);
    
    toast.success(`Queue ${selectCallQueue.queueNumber} marked as reactivated and called`, { autoClose: 2000 });

  } catch (err) {
    console.error('Error calling selected queue:', err);
    alert('Failed to reactivate queue');
  }
};







