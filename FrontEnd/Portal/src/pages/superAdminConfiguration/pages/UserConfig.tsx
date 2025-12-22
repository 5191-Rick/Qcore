import { useState, useMemo} from 'react';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useOutletContext } from 'react-router-dom';
import { deleteUserApi, fetchUserListApi, createUserApi } from '../../../api/configuration';
import { Trash2 } from 'lucide-react';
import DeleteModal from '../components/DeleteModal';
import AddModal, { FormField as AddFormField } from '../components/AddModal';
import Pagination from '../components/pagination';
import { usePagination } from '../hooks/usePagination';
import { UserGetList } from '../../../types/Configuration';


interface OutletContext {
  isAddModalOpen: boolean;
  setIsAddModalOpen: (open: boolean) => void;
}

// Password field component that manages its own show/hide state
const PasswordFieldWithToggle = ({ value, onChange, disabled }: { value: string, onChange: (val: string) => void, disabled: boolean }) => {
  const [showPassword, setShowPassword] = useState(false);
  
  return (
    <div className="space-y-2">
      <input
        type={showPassword ? 'text' : 'password'}
        value={value || ''}
        onChange={(e) => onChange(e.target.value)}
        disabled={disabled}
        placeholder="Enter password"
        className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
        required
      />
      <div className="flex items-center gap-2">
        <input
          type="checkbox"
          id="show-password"
          checked={showPassword}
          onChange={(e) => setShowPassword(e.target.checked)}
          className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
        />
        <label
          htmlFor="show-password"
          className="text-sm text-gray-700 cursor-pointer select-none"
        >
          Show password
        </label>
      </div>
    </div>
  );
};

const UserTable = () => {
  const queryClient = useQueryClient();
  const { isAddModalOpen, setIsAddModalOpen } = useOutletContext<OutletContext>();
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState<UserGetList | null>(null);

  const { data: users, isLoading, error } = useQuery({
    queryKey: ['users'],
    queryFn: fetchUserListApi,
  });

  // Use pagination hook
  const {
    currentPage,
    totalPages,
    paginatedData: paginatedUsers,
    handlePageChange,
    resetToFirstPage
  } = usePagination({ data: users });

  const handleDeleteClick = (user: UserGetList) => {
    setSelectedUser(user);
    setIsDeleteOpen(true);
  };

  const handleDeleteConfirm = async () => {
    if (!selectedUser) return;
    try {
      await deleteUserApi(selectedUser.guid);
      queryClient.invalidateQueries({ queryKey: ['users'] });
      setIsDeleteOpen(false);
    } catch (error: any) {
      const errorMessage = error.response?.data?.message 
        || error.response?.data 
        || error.message 
        || 'Failed to delete user';
      
      alert(errorMessage); // You can replace this with a toast notification
    }
  };

  const handleAddConfirm = async (formData: Record<string, any>) => {
    try {
      await createUserApi({
        userName: formData.userName,
        password: formData.password,
      });
      
      queryClient.invalidateQueries({ queryKey: ['users'] });
      resetToFirstPage();
      setIsAddModalOpen(false);
    } catch (error: any) {
      const errorMessage = error.response?.data?.message 
        || error.response?.data 
        || error.message 
        || 'Failed to create user';
      
      throw new Error(errorMessage);
    }
  };

  const addFields = useMemo((): AddFormField[] => {
    return [
      {
        name: 'userName',
        label: 'Username',
        type: 'text',
        required: true,
        placeholder: 'Enter username',
        defaultValue: ''
      },
      {
        name: 'password',
        label: 'Password',
        type: 'text',
        required: true,
        placeholder: 'Enter password',
        defaultValue: '',
        renderCustom: (value, onChange, disabled) => (
          <PasswordFieldWithToggle 
            value={value} 
            onChange={onChange} 
            disabled={disabled} 
          />
        )
      }
    ];
  }, []); // No dependencies - fields never change

return (
  <>
    {isLoading && (
      <div className="flex items-center justify-center p-12">
        <div className="text-gray-500">Loading...</div>
      </div>
    )}

    {error && (
      <div className="flex items-center justify-center p-12">
        <div className="text-red-500">Error: {error.message}</div>
      </div>
    )}

    {!isLoading && !error && (!users || users.length === 0) && (
      <div className="flex items-center justify-center p-12">
        <div className="text-gray-500">No data found</div>
      </div>
    )}

    {!isLoading && !error && users && users.length > 0 && (
     <>
      <div className="overflow-x-auto">
        <table className="w-full">
          <thead>
            <tr className="bg-red-600 border-b border-gray-200">
              <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                Username
              </th>
              <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                Permissions
              </th>
              <th className="table-header-cell px-2 py-3 text-middle text-sm border-r border-gray-200 w-20">
                Actions
              </th>
            </tr>
          </thead>
          <tbody>
            {paginatedUsers.map((user, index) => (
              <tr 
                key={user.guid || index}
                className={`border-b border-gray-200 ${
                    index % 2 === 0 ? 'bg-white' : 'bg-gray-100'         
                } hover:bg-gray-100`}       
              >
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {user.username}
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  </td>
                <td className="px-6 py-4">
                  <div className="p-0.5 flex items-center justify-center gap-x-0.5">
                    <button
                      onClick={() => handleDeleteClick(user)}
                      className="btn-icon btn-icon-edit cursor-pointer"
                      title="Delete"
                    >
                      <Trash2 size={18} />
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
        <Pagination
        currentPage={currentPage}
        totalPages={totalPages}
        totalItems={users.length}
        itemLabel="users"
        onPageChange={handlePageChange}
      />

      </>
    )}

      {/* Pagination */}
     
      <DeleteModal
        isOpen={isDeleteOpen}
        onClose={() => setIsDeleteOpen(false)}
        itemName={selectedUser?.username || ''}
        onConfirm={handleDeleteConfirm}
      />

      <AddModal
        isOpen={isAddModalOpen}
        onClose={() => setIsAddModalOpen(false)}
        title="Add User"
        fields={addFields}
        onConfirm={handleAddConfirm}
      />
    </>
  );
};

export default UserTable;