interface PaginationProps {
  currentPage: number;
  totalPages: number;
  totalItems: number;
  itemLabel: string; // e.g., "displays", "kiosks", "services"
  onPageChange: (page: number) => void;
}

const Pagination = ({ 
  currentPage, 
  totalPages, 
 
  onPageChange 
}: PaginationProps) => {
  return (
    <div className="border-t border-gray-200 px-4 py-3 flex justify-between items-center">
      <p className="text-gray-600">
        Page {currentPage} of {totalPages}
      </p>
      <div className="flex gap-2 items-center">
        <button
          disabled={currentPage === 1}
          onClick={() => onPageChange(1)}
          className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-400 transition-colors cursor-pointer"
        >
          First
        </button>
        <button
          disabled={currentPage === 1}
          onClick={() => onPageChange(Math.max(1, currentPage - 1))}
          className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-400 transition-colors cursor-pointer"
        >
          Previous
        </button>
        <button
          disabled={currentPage === totalPages}
          onClick={() => onPageChange(Math.min(currentPage + 1, totalPages))}
          className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-400 transition-colors cursor-pointer"
        >
          Next
        </button>
        <button
          disabled={currentPage === totalPages}
          onClick={() => onPageChange(totalPages)}
          className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-400 transition-colors cursor-pointer"
        >
          Last
        </button>
      </div>
    </div>
  );
};

export default Pagination;