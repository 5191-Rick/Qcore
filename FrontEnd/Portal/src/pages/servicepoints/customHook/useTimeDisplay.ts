import { useState, useEffect, useMemo } from 'react';
import { fetchCurrentTimeApi } from '../../../api/timezoneApi';
import { useQuery } from '@tanstack/react-query';

/**
 * Hook for displaying waiting time - always live updating from createTime to now
 * Use for: Active queues showing how long they've been waiting
 */
// export const useWaitTime = (createTime: string) => {
//   const [now, setNow] = useState(new Date());

//   useEffect(() => {
//     const interval = setInterval(() => setNow(new Date()), 60000);
//     return () => clearInterval(interval);
//   }, []);

//   const timeDisplay = useMemo(() => {
//     const created = new Date(createTime);
//     let diffMs = now.getTime() - created.getTime();

  
//     if (diffMs < 0) diffMs = 0;
//     const totalMinutes = Math.floor(diffMs / 60000);
//     const hours = Math.floor(totalMinutes / 60);
//     const minutes = totalMinutes % 60;
//     return `${hours}h ${minutes}m`;
//   }, [now, createTime]);

//   return timeDisplay;
// };

export const useWaitTime = (createTime: string) => {
  const [now, setNow] = useState(Date.now());

  const { data: serverNow } = useQuery({
    queryKey: ['server-time'],
    queryFn: fetchCurrentTimeApi,
    staleTime: Infinity,
    gcTime: Infinity,
  });

  useEffect(() => {
    const interval = setInterval(() => {
      setNow(Date.now());
    }, 60_000);

    return () => clearInterval(interval);
  }, []);

  const timeDisplay = useMemo(() => {
    if (!serverNow) return '0h 0m';

    const offset =
      new Date(serverNow).getTime() - Date.now();

    const effectiveNow = now + offset;

    let diffMs =
      effectiveNow - new Date(createTime).getTime();

    if (diffMs < 0) diffMs = 0;

    const totalMinutes = Math.floor(diffMs / 60000);
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;

    return `${hours}h ${minutes}m`;
  }, [createTime, serverNow, now]);

  return timeDisplay;
};
/**
 * Hook for calculating time difference between two points
 * Use for: Service duration, completed times, time between status changes

 */
export const useTimeDifference = (fromTime: string, toTime?: string) => {
  const [now, setNow] = useState(new Date());

  // Only run timer if toTime is not provided (live calculation)
  useEffect(() => {
    if (toTime) return; // Don't run timer for static calculations
    
    const interval = setInterval(() => setNow(new Date()), 60000);
    return () => clearInterval(interval);
  }, [toTime]);

  const timeDisplay = useMemo(() => {
    const from = new Date(fromTime);
    const to = toTime ? new Date(toTime) : now;
    const diffMs = to.getTime() - from.getTime();
    
    // Handle negative time differences
    const absDiffMs = Math.abs(diffMs);
    const totalMinutes = Math.floor(absDiffMs / 60000);
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;
    
    const timeString = `${hours}h ${minutes}m`;
    return diffMs < 0 ? `-${timeString}` : timeString;
  }, [now, fromTime, toTime]);

  return timeDisplay;
};