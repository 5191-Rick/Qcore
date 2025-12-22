import { useQuery } from '@tanstack/react-query';
import { fetchUserContextApi } from '../../api/userContextApi';

export const useUserContext = () => {
  const { data: userContext, isLoading, error } = useQuery({
    queryKey: ['userContext'],
    queryFn: fetchUserContextApi,
    staleTime: Infinity, // Data never becomes stale - won't refetch
    gcTime: Infinity, // Cache persists forever (formerly cacheTime in v4)
    refetchOnWindowFocus: false, 
    refetchOnMount: false, 
    refetchOnReconnect: false, 
    retry: 1, 
  });

  return {
    userContext,
    username: userContext?.username || '',
    isLoading,
    error,
  };
};