import { useMemo } from 'react';
import { QueueItem } from '../../../types/Queue';

interface SidebarItem {
  id: string;
  label: string;
  count: number | null;
  path: string;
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
  return useMemo(() => [
    { 
      id: 'Active', 
      label: 'Active', 
      count: queues.filter(q => q.statusId === 1 || q.statusId === 2).length, 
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
  ], [queues, missQueues, storedQueues, endedQueues]);
};