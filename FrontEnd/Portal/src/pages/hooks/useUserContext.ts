import { useQuery } from '@tanstack/react-query';
import { fetchUserContextApi } from '../../api/userContextApi';

export const useUserContext = () => {
  const { data: userContext, isLoading, error } = useQuery({
    queryKey: ['userContext'],
    queryFn: fetchUserContextApi,
    refetchOnWindowFocus: false, 
    refetchOnMount: true, 
    refetchOnReconnect: false, 
    retry: 1, 
  });

  return {
    userContext,
    username: userContext?.username || '',
    guid: userContext?.guid || '', 
    isLoading,
    error,
  };
};