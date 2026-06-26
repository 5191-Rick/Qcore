import { useMemo } from 'react';
import { QueueItem } from '../../../types/Queue';
import { QUEUE_STATUS_ENUM } from '../../../constants/enum';


interface SidebarItem {
  id: string;
  label: string;
  count?: number | null;
  path?: string;
  isHeader?: boolean;
}

interface UseSidebarItemsProps {
  queues: QueueItem[];
  missQueues: QueueItem[];
  storedQueues: QueueItem[];
  endedQueues: QueueItem[]; 
}

export const useSidebarItems = ({ 
  queues, 
  missQueues, 
  storedQueues,
  endedQueues,
}: UseSidebarItemsProps): SidebarItem[] => {
    const servicePointName =localStorage.getItem('selectedServicePointName') || '';

  return useMemo(() => [
  {
      id: 'service-point-name',
      label: `Service Point (${servicePointName})`,
      isHeader: true,
    },
    
    { 
      id: 'Active', 
      label: 'Active', 
      count: queues.filter(q => q.statusId === QUEUE_STATUS_ENUM.WAITING || q.statusId === QUEUE_STATUS_ENUM.SERVING).length, 
      path: '/servicePoint' 
    },
    { 
      id: 'Missed', 
      label: 'Missed', 
      count: missQueues.length, 
      path: '/servicePoint/missed' 
    },
    { 
      id: 'Stored', 
      label: 'Stored', 
      count: storedQueues.length, 
      path: '/servicePoint/stored'
    },
    { 
      id: 'Ended', 
      label: 'Ended', 
      count: endedQueues.length, 
      path: '/servicePoint/ended'
    },
    { 
      id: 'Search', 
      label: 'Search', 
      count: null, 
      path: '/servicepoint/searchQueue'  
    }
  ], [servicePointName,queues, missQueues, storedQueues, endedQueues]);
};