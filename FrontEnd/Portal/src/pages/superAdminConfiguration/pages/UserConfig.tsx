import { useState, useMemo} from 'react';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useOutletContext } from 'react-router-dom';
import { deleteUserApi, fetchUserListApi, createUserApi, editUserApi, fetchAvailableModulesListApi } from '../../../api/configuration';
import { Pencil, Trash2 } from 'lucide-react';
import DeleteModal from '../components/DeleteModal';
import AddModal, { FormField as AddFormField } from '../components/AddModal';
import Pagination from '../components/pagination';
import { usePagination } from '../hooks/usePagination';
import { UserDto } from '../../../types/Configuration';
import EditModal, { FormField } from '../components/EditModal';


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
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState<UserDto | null>(null);

  const { data: users, isLoading, error } = useQuery({
    queryKey: ['users'],
    queryFn: fetchUserListApi,
  });

  const { data: availableModules } = useQuery({
    queryKey: ['availableModules'],
    queryFn: fetchAvailableModulesListApi,
  });


  // Use pagination hook
  const {
    currentPage,
    totalPages,
    paginatedData: paginatedUsers,
    handlePageChange,
    resetToFirstPage
  } = usePagination({ data: users });

  const handleDeleteClick = (user: UserDto) => {
    setSelectedUser(user);
    setIsDeleteOpen(true);
  };

  const handleEditClick = (user: UserDto) => {
    setSelectedUser(user);
    setIsEditOpen(true);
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

  const handleEditConfirm = async (formData: Record<string, any>) => {
    if (!selectedUser) return;

      const isSuperAdmin = formData.isSuperAdmin === 'true' || formData.isSuperAdmin === true;
    
    await editUserApi({
      guid: selectedUser.guid,
      userName: formData.userName,
      displayName: formData.displayName,
      isSuperAdmin: isSuperAdmin,
      mappedModulesIdList: formData.mappedModulesList || [],
    });
    
    queryClient.invalidateQueries({ queryKey: ['users'] });
  };

  const handleAddConfirm = async (formData: Record<string, any>) => {
    try {
      const isSuperAdmin = formData.isSuperAdmin === 'true' || formData.isSuperAdmin === true;

      await createUserApi({
        userName: formData.userName,
        displayName: formData.displayName,
        password: formData.password,
        isSuperAdmin: isSuperAdmin,
        mappedModulesIdList: formData.mappedModulesList || [],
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

  const getAddFields = (): AddFormField[] => {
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
        name: 'displayName',
        label: 'Display Name',
        type: 'text',
        required: true,
        placeholder: 'Enter Name to display with',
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
      },
      {
        name: 'isSuperAdmin',
        label: 'Super Admin Permissions',
        type: 'select',
        required: true,
        defaultValue: true,
        options: [
          { label: 'Yes', value: true },
          { label: 'No', value: false }
        ]
      },
      {
        name: 'mappedModulesList',
        label: 'Module Permissions',
        type: 'text',
        required: true,
        defaultValue: [],
        renderCustom: (value, onChange, disabled) => {
          const selectedModulesIds = Array.isArray(value) ? value : [];
          
          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Modules</p>
              {availableModules?.map((availableModule) => {
                const isChecked = selectedModulesIds.includes(availableModule.id);

                return (
                  <div 
                    key={availableModule.id} 
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                  >
                    <input
                      type="checkbox"
                      id={`add-module-${availableModule.id}`}
                      checked={isChecked}
                      onChange={(e) => {
                        if (e.target.checked) {
                          onChange([...selectedModulesIds, availableModule.id]);
                        } else {
                          onChange(selectedModulesIds.filter((id: number) => id !== availableModule.id));
                        }
                      }}
                      disabled={disabled}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                    />
                    <label
                      htmlFor={`add-servicepoint-${availableModule.id}`}
                      className="ml-3 text-sm text-gray-800 cursor-pointer"
                    >
                      {availableModule.name}
                    </label>
                  </div>
                );
              })}
              
              {!availableModules || availableModules.length === 0 ? (
                <p className="text-sm text-gray-400 italic">No modules available</p>
              ) : null}
            </div>
          );
        }
      }
    ];
  }

  const getEditFields = (): FormField[] => {
    const selectedModules = selectedUser?.mappedModulesList.map(sp => sp.id);
    const isSuperAdmin = selectedUser?.isSuperAdmin === true;

    return [
      {
        name: 'userName',
        label: 'Username',
        type: 'text',
        required: true,
        placeholder: 'Enter username',
        value: selectedUser?.username
      },
      {
        name: 'displayName',
        label: 'Display Name',
        type: 'text',
        required: true,
        placeholder: 'Enter Name to display with',
        value: selectedUser?.displayName
      },
      {
        name: 'isSuperAdmin',
        label: 'Is Super Admin',
        type: 'select',
        required: true,
        value: isSuperAdmin,
        options: [
          { label: 'Yes', value: true },
          { label: 'No', value: false }
        ]
      },
      {
        name: 'mappedModulesList',
        label: 'Module Permissions',
        type: 'text',
        required: true,
        value: selectedModules,
        renderCustom: (value, onChange, disabled) => {
          const selectedModulesIds = Array.isArray(value) ? value : [];

          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Modules</p>
              {availableModules?.map((availableModule) => {
                const isChecked = selectedModulesIds.includes(availableModule.id);

                return (
                  <div 
                    key={availableModule.id} 
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                  >
                    <input
                      type="checkbox"
                      id={`add-module-${availableModule.id}`}
                      checked={isChecked}
                      onChange={(e) => {
                        if (e.target.checked) {
                          onChange([...selectedModulesIds, availableModule.id]);
                        } else {
                          onChange(selectedModulesIds.filter((id: number) => id !== availableModule.id));
                        }
                      }}
                      disabled={disabled}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                    />
                    <label
                      htmlFor={`add-servicepoint-${availableModule.id}`}
                      className="ml-3 text-sm text-gray-800 cursor-pointer"
                    >
                      {availableModule.name}
                    </label>
                  </div>
                );
              })}
              
              {!availableModules || availableModules.length === 0 ? (
                <p className="text-sm text-gray-400 italic">No modules available</p>
              ) : null}
            </div>
          );
        }
      }
    ];
  }; 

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
                Display Name
              </th>
              <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200 w-40">
                Is Super Admin
              </th>
              <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200 w-150">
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
                  {user.displayName}
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {user.isSuperAdmin ? 'Yes' : 'No'}
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {
                    (user.isSuperAdmin ? 
                      <div className="flex flex-wrap gap-2">
                        <span 
                          className="inline-flex items-center px-2 py-1 rounded bg-red-600 text-white text-bold text-xs"
                        >
                          Super Admin
                        </span>
                      </div>
                    : (user.mappedModulesList && user.mappedModulesList.length > 0 ? (
                      <div className="flex flex-wrap gap-2">
                        {user.mappedModulesList.map((module, idx) => (
                          <span 
                            key={idx}
                            className="inline-flex items-center px-2 py-1 rounded bg-blue-100 text-blue-700 text-xs"
                          >
                            {module.name}
                          </span>
                        ))}
                      </div>
                    ) : (
                      <span className="text-gray-400 text-sm">No permission added</span>
                    )))}
                </td>
                <td className="px-6 py-4">
                  <div className="p-0.5 flex items-center justify-center gap-x-0.5">
                    <button
                      onClick={() => handleEditClick(user)}
                      className="btn-icon btn-icon-edit cursor-pointer"
                      title="Edit"
                    >
                      <Pencil size={18} />
                    </button>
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

      <EditModal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit User"
        fields={getEditFields()}
        onConfirm={handleEditConfirm}
      />

      <AddModal
        isOpen={isAddModalOpen}
        onClose={() => setIsAddModalOpen(false)}
        title="Add User"
        fields={getAddFields()}
        onConfirm={handleAddConfirm}
      />
    </>
  );
};

export default UserTable;