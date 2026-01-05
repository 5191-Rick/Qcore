import { useState, useMemo } from 'react';
import { ITEMS_PER_PAGE } from '../constants/pagination';

interface UsePaginationProps<T> {
  data: T[] | undefined;
}

interface UsePaginationReturn<T> {
  currentPage: number;
  totalPages: number;
  paginatedData: T[];
  handlePageChange: (page: number) => void;
  resetToFirstPage: () => void;
}

export function usePagination<T>({ data }: UsePaginationProps<T>): UsePaginationReturn<T> {
  const [currentPage, setCurrentPage] = useState(1);

  // Pagination calculations
  const { paginatedData, totalPages } = useMemo(() => {
    if (!data) return { paginatedData: [], totalPages: 0 };
    
    const startIndex = (currentPage - 1) * ITEMS_PER_PAGE;
    const endIndex = startIndex + ITEMS_PER_PAGE;
    const paginatedData = data.slice(startIndex, endIndex);
    const totalPages = Math.ceil(data.length / ITEMS_PER_PAGE);
    
    return { paginatedData, totalPages };
  }, [data, currentPage]);

  const handlePageChange = (page: number) => {
    setCurrentPage(page);
  };

  const resetToFirstPage = () => {
    setCurrentPage(1);
  };

  return {
    currentPage,
    totalPages,
    paginatedData,
    handlePageChange,
    resetToFirstPage,
  };
}