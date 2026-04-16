import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { useOutletContext } from "react-router-dom";
import {
  deleteUserApi,
  fetchUserListApi,
  createUserApi,
  editUserApi,
  fetchAvailableModulesListApi,
  changePasswordApi,
} from "../../../api/configuration";
import { Pencil, Trash2, RotateCcwKey } from "lucide-react";
import DeleteModal from "../components/DeleteModal";
import AddModal, { FormField as AddFormField } from "../components/AddModal";
import Pagination from "../components/pagination";
import { usePagination } from "../hooks/usePagination";
import { UserDto } from "../../../types/Configuration";
import EditModal, { FormField } from "../components/EditModal";
import { fetchIsSuperAdminApi } from "../../../api/userContextApi";
import { useUserContext } from "../../hooks/useUserContext";
import { FaCheck, FaEye, FaEyeSlash, FaTimes } from "react-icons/fa";

const USER_USERNAME_LENGTH: number = 256;
const USER_DISPLAY_NAME_LENGTH: number = 256;
const USER_PASSWORD_NAME_LENGTH: number = 256;

interface OutletContext {
  isAddModalOpen: boolean;
  setIsAddModalOpen: (open: boolean) => void;
}

const PasswordRequirements = ({ password }: { password: string }) => {
  const requirements = [
    {
      label: "At least 6 characters",
      met: password.length >= 6,
      required: true,
    },
    {
      label: "Contains a number (0-9)",
      met: /\d/.test(password),
      required: true,
    },
    {
      label: "Contains an uppercase letter (A-Z)",
      met: /[A-Z]/.test(password),
      required: true,
    },

    {
      label: "Contains a special character (!@#$%^&*)",
      met: /[^a-zA-Z0-9]/.test(password),
      required: true,
    },
  ];

  return (
    <div className="mt-3 space-y-2">
      <p className="text-sm font-medium text-gray-700">
        Password Requirements:
      </p>
      {requirements.map((req, index) => (
        <div key={index} className="flex items-center gap-2">
          {req.met ? (
            <FaCheck className="text-green-500 text-sm flex-shrink-0" />
          ) : (
            <FaTimes className="text-gray-300 text-sm flex-shrink-0" />
          )}
          <span
            className={`text-sm ${req.met ? "text-green-600" : "text-gray-500"}`}
          >
            {req.label}
            {req.required && <span className="text-red-500 ml-1">*</span>}
          </span>
        </div>
      ))}
    </div>
  );
};

// Password field component that manages its own show/hide state
const PasswordFieldWithToggle = ({
  value,
  onChange,
  disabled,
}: {
  value: string;
  onChange: (val: string) => void;
  disabled: boolean;
}) => {
  const [showPassword, setShowPassword] = useState(false);

  return (
    <div className="space-y-2">
      <div className="relative">
        <input
          type={showPassword ? "text" : "password"}
          value={value || ""}
          onChange={(e) => onChange(e.target.value)}
          disabled={disabled}
          placeholder="Enter password"
          className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
          required
        />
        <button
          type="button"
          onClick={() => setShowPassword(!showPassword)}
          className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-500 hover:text-gray-700"
          disabled={disabled}
        >
          {showPassword ? <FaEyeSlash /> : <FaEye />}
        </button>
      </div>
      <PasswordRequirements password={value || ""} />
    </div>
  );
};

// Change Password Modal Component
const ChangePasswordModal = ({
  isOpen,
  onClose,
  username,
  onConfirm,
}: {
  isOpen: boolean;
  onClose: () => void;
  username: string;
  onConfirm: (password: string) => Promise<void>;
}) => {
  const [newPassword, setNewPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState("");

  const handleClose = () => {
    setNewPassword("");
    setShowPassword(false);
    setError("");
    onClose();
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");

    if (newPassword.length < 6) {
      setError("Password must be at least 6 characters long");
      return;
    }

    try {
      setIsSubmitting(true);
      await onConfirm(newPassword);
      handleClose();
    } catch (err: any) {
      setError(err.message || "Failed to change password");
    } finally {
      setIsSubmitting(false);
    }
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl w-full max-w-md mx-4">
        <div className="px-6 py-4 border-b border-gray-200">
          <h2 className="text-xl font-semibold text-gray-800">
            Change Password
          </h2>
          <p className="text-sm text-gray-600 mt-1">
            User: <span className="font-medium">{username}</span>
          </p>
        </div>

        <form onSubmit={handleSubmit} className="px-6 py-4">
          {error && (
            <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-md">
              <p className="text-sm text-red-600">{error}</p>
            </div>
          )}

          <div className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                New Password <span className="text-red-500">*</span>
              </label>
              <input
                type={showPassword ? "text" : "password"}
                value={newPassword}
                onChange={(e) => setNewPassword(e.target.value)}
                placeholder="Enter new password"
                className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                required
                disabled={isSubmitting}
              />
            </div>

            <div className="flex items-center gap-2">
              <input
                type="checkbox"
                id="show-password-change"
                checked={showPassword}
                onChange={(e) => setShowPassword(e.target.checked)}
                className="w-4 h-4 text-blue-600 border-gray-300 rounded  cursor-pointer"
                disabled={isSubmitting}
              />
              <label
                htmlFor="show-password-change"
                className="text-sm text-gray-700 cursor-pointer select-none"
              >
                Show passwords
              </label>
            </div>
            <PasswordRequirements password={newPassword} />
          </div>

          <div className="flex justify-end gap-3 mt-6">
            <button
              type="button"
              onClick={handleClose}
              disabled={isSubmitting}
              className="px-4 py-2 text-sm font-medium text-gray-700 bg-gray-100 rounded-md hover:bg-gray-200 disabled:opacity-50 cursor-pointer"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={isSubmitting}
              className="px-4 py-2 text-sm font-medium text-white bg-primary rounded-md hover:bg-[#f19c9e] disabled:opacity-50 cursor-pointer"
            >
              {isSubmitting ? "Changing..." : "Change Password"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

const UserTable = () => {
  const queryClient = useQueryClient();
  const { isAddModalOpen, setIsAddModalOpen } =
    useOutletContext<OutletContext>();
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [isChangePasswordOpen, setIsChangePasswordOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState<UserDto | null>(null);
  const { guid: currentUserGuid } = useUserContext();

  const {
    data: users,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["users"],
    queryFn: fetchUserListApi,
    refetchOnWindowFocus: false,
  });

  const { data: availableModules } = useQuery({
    queryKey: ["availableModules"],
    queryFn: fetchAvailableModulesListApi,
    refetchOnWindowFocus: false,
  });

  const { data: isCurrentUserSuperAdmin = false } = useQuery({
    queryKey: ["isSuperAdmin"],
    queryFn: fetchIsSuperAdminApi,
    refetchOnWindowFocus: false,
  });

  // Use pagination hook
  const {
    currentPage,
    totalPages,
    paginatedData: paginatedUsers,
    handlePageChange,
    resetToFirstPage,
  } = usePagination({ data: users });

  const handleDeleteClick = (user: UserDto) => {
    setSelectedUser(user);
    setIsDeleteOpen(true);
  };

  const handleEditClick = (user: UserDto) => {
    setSelectedUser(user);
    setIsEditOpen(true);
  };

  const handleChangePasswordClick = (user: UserDto) => {
    setSelectedUser(user);
    setIsChangePasswordOpen(true);
  };

  const handleDeleteConfirm = async () => {
    if (!selectedUser) return;
    try {
      await deleteUserApi(selectedUser.guid);
      queryClient.invalidateQueries({ queryKey: ["users"] });
      setIsDeleteOpen(false);
    } catch (error: any) {
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data ||
        error.message ||
        "Failed to delete user";

      alert(errorMessage);
    }
  };

  const handleChangePasswordConfirm = async (newPassword: string) => {
    if (!selectedUser) return;

    try {
      await changePasswordApi(selectedUser.guid, newPassword);
      alert("Password changed successfully");
    } catch (error: any) {
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data ||
        error.message ||
        "Failed to change password";

      throw new Error(errorMessage);
    }
  };

  const handleEditConfirm = async (formData: Record<string, any>) => {
    if (!selectedUser) return;

    const isSuperAdmin =
      formData.isSuperAdmin === "true" || formData.isSuperAdmin === true;

    await editUserApi({
      guid: selectedUser.guid,
      userName: formData.userName,
      displayName: formData.displayName,
      isSuperAdmin: isSuperAdmin,
      mappedModulesIdList: formData.mappedModulesList || [],
    });

    queryClient.invalidateQueries({ queryKey: ["users"] });
  };

  const handleAddConfirm = async (formData: Record<string, any>) => {
    try {
      const isSuperAdmin =
        formData.isSuperAdmin === "true" || formData.isSuperAdmin === true;

      await createUserApi({
        userName: formData.userName,
        displayName: formData.displayName,
        password: formData.password,
        isSuperAdmin: isSuperAdmin,
        mappedModulesIdList: formData.mappedModulesList || [],
      });

      queryClient.invalidateQueries({ queryKey: ["users"] });
      resetToFirstPage();
      setIsAddModalOpen(false);
    } catch (error: any) {
      const errorMessage =
        error.response?.data?.message ||
        error.response?.data ||
        error.message ||
        "Failed to create user";

      throw new Error(errorMessage);
    }
  };

  const getAddFields = (): AddFormField[] => {
    return [
      {
        name: "userName",
        label: "Username",
        type: "text",
        required: true,
        maxLength: USER_USERNAME_LENGTH,
        placeholder: "Enter username",
        defaultValue: "",
      },
      {
        name: "displayName",
        label: "Display Name",
        type: "text",
        required: true,
        maxLength: USER_DISPLAY_NAME_LENGTH,
        placeholder: "Enter Name to display with",
        defaultValue: "",
      },
      {
        name: "password",
        label: "Password",
        type: "text",
        required: true,
        maxLength: USER_PASSWORD_NAME_LENGTH,
        placeholder: "Enter password",
        defaultValue: "",
        renderCustom: (value, onChange, disabled) => (
          <PasswordFieldWithToggle
            value={value}
            onChange={onChange}
            disabled={disabled}
          />
        ),
      },
      {
        name: "isSuperAdmin",
        label: "Super Admin Permissions",
        type: "select",
        required: true,
        defaultValue: "true",
        options: [
          { label: "Yes", value: true },
          { label: "No", value: false },
        ],
      },
      {
        name: "mappedModulesList",
        label: "Module Permissions",
        type: "text",
        required: true,
        defaultValue: [],
        renderCustom: (value, onChange, disabled, formData) => {
          const isSuperAdmin =
            formData?.isSuperAdmin === "true" ||
            formData?.isSuperAdmin === true;

          const selectedModulesIds = Array.isArray(value) ? value : [];
          if (
            isSuperAdmin &&
            availableModules &&
            selectedModulesIds.length !== availableModules.length
          ) {
            const allModuleIds = availableModules.map((m) => m.id);
            setTimeout(() => onChange(allModuleIds), 0);
          }

          if (isSuperAdmin) {
            return (
              <div className="p-4 bg-blue-50 border border-blue-200 rounded-md">
                <p className="text-sm text-blue-800 font-medium">
                  Super Admin are granted access to all modules
                </p>
              </div>
            );
          }

          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Select Modules</p>
              {availableModules?.map((availableModule) => {
                const isChecked = selectedModulesIds.includes(
                  availableModule.id,
                );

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
                          onChange(
                            selectedModulesIds.filter(
                              (id: number) => id !== availableModule.id,
                            ),
                          );
                        }
                      }}
                      disabled={disabled}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                    />
                    <label
                      htmlFor={`add-module-${availableModule.id}`}
                      className="ml-3 text-sm text-gray-800 cursor-pointer"
                    >
                      {availableModule.name}
                    </label>
                  </div>
                );
              })}

              {!availableModules || availableModules.length === 0 ? (
                <p className="text-sm text-gray-400 italic">
                  No modules available
                </p>
              ) : null}
            </div>
          );
        },
      },
    ];
  };

  const getEditFields = (): FormField[] => {
    const selectedModules = selectedUser?.mappedModulesList.map((sp) => sp.id);
    const isSuperAdmin = selectedUser?.isSuperAdmin === true;

    return [
      {
        name: "userName",
        label: "Username",
        type: "text",
        required: true,
        maxLength: USER_USERNAME_LENGTH,
        placeholder: "Enter username",
        value: selectedUser?.username,
      },
      {
        name: "displayName",
        label: "Display Name",
        type: "text",
        required: true,
        maxLength: USER_DISPLAY_NAME_LENGTH,
        placeholder: "Enter Name to display with",
        value: selectedUser?.displayName,
      },
      {
        name: "isSuperAdmin",
        label: "Is Super Admin",
        type: "select",
        required: true,
        //value: isSuperAdmin,
        value: isSuperAdmin.toString(),
        /* options: [
        { label: 'Yes', value: true },
        { label: 'No', value: false }
      ] */
        options: [
          { label: "Yes", value: "true" },
          { label: "No", value: "false" },
        ],
      },
      {
        name: "mappedModulesList",
        label: "Module Permissions",
        type: "text",
        required: true,
        value: selectedModules,
        renderCustom: (value, onChange, disabled, formData) => {
          const isSuperAdminEdit =
            formData?.isSuperAdmin === "true" ||
            formData?.isSuperAdmin === true;

          const selectedModulesIds = Array.isArray(value) ? value : [];
          if (
            isSuperAdminEdit &&
            availableModules &&
            selectedModulesIds.length !== availableModules.length
          ) {
            const allModuleIds = availableModules.map((m) => m.id);
            setTimeout(() => onChange(allModuleIds), 0);
          }

          if (isSuperAdminEdit) {
            return (
              <div className="p-4 bg-blue-50 border border-blue-200 rounded-md">
                <p className="text-sm text-blue-800 font-medium">
                  Super Admin are granted access to all modules
                </p>
              </div>
            );
          }

          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Select Modules</p>
              {availableModules?.map((availableModule) => {
                const isChecked = selectedModulesIds.includes(
                  availableModule.id,
                );

                return (
                  <div
                    key={availableModule.id}
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                  >
                    <input
                      type="checkbox"
                      id={`edit-module-${availableModule.id}`}
                      checked={isChecked}
                      onChange={(e) => {
                        if (e.target.checked) {
                          onChange([...selectedModulesIds, availableModule.id]);
                        } else {
                          onChange(
                            selectedModulesIds.filter(
                              (id: number) => id !== availableModule.id,
                            ),
                          );
                        }
                      }}
                      disabled={disabled}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                    />
                    <label
                      htmlFor={`edit-module-${availableModule.id}`}
                      className="ml-3 text-sm text-gray-800 cursor-pointer"
                    >
                      {availableModule.name}
                    </label>
                  </div>
                );
              })}

              {!availableModules || availableModules.length === 0 ? (
                <p className="text-sm text-gray-400 italic">
                  No modules available
                </p>
              ) : null}
            </div>
          );
        },
      },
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
                <tr className="bg-primary border-b border-gray-200">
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

                  {isCurrentUserSuperAdmin && (
                    <th className="table-header-cell px-2 py-3 text-middle text-sm border-r border-gray-200 w-20">
                      Actions
                    </th>
                  )}
                </tr>
              </thead>
              <tbody>
                {paginatedUsers.map((user, index) => (
                  <tr
                    key={user.guid || index}
                    className={`border-b border-gray-200 ${
                      index % 2 === 0 ? "bg-white" : "bg-gray-100"
                    } hover:bg-gray-100`}
                  >
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {user.username}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {user.displayName}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {user.isSuperAdmin ? "Yes" : "No"}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {user.isSuperAdmin ? (
                        <div className="flex flex-wrap gap-2">
                          <span className="inline-flex items-center px-2 py-1 rounded bg-primary text-white text-bold text-xs">
                            Super Admin
                          </span>
                        </div>
                      ) : user.mappedModulesList &&
                        user.mappedModulesList.length > 0 ? (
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
                        <span className="text-gray-400 text-sm">
                          No permission added
                        </span>
                      )}
                    </td>

                    {isCurrentUserSuperAdmin && (
                      <td className="px-6 py-4">
                        <div className="p-0.5 flex items-center justify-center gap-x-0.5">
                          {user.guid !== currentUserGuid && (
                            <button
                              onClick={() => handleChangePasswordClick(user)}
                              className="btn-icon btn-icon-edit cursor-pointer"
                              title="Change Password"
                            >
                              <RotateCcwKey size={23} />
                            </button>
                          )}

                          <button
                            onClick={() => handleEditClick(user)}
                            className="btn-icon btn-icon-edit cursor-pointer"
                            title="Edit"
                          >
                            <Pencil size={18} />
                          </button>

                          {user.guid !== currentUserGuid && (
                            <button
                              onClick={() => handleDeleteClick(user)}
                              className="btn-icon btn-icon-edit cursor-pointer"
                              title="Delete"
                            >
                              <Trash2 size={18} />
                            </button>
                          )}
                        </div>
                      </td>
                    )}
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

      <DeleteModal
        isOpen={isDeleteOpen}
        onClose={() => setIsDeleteOpen(false)}
        itemName={selectedUser?.username || ""}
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

      <ChangePasswordModal
        isOpen={isChangePasswordOpen}
        onClose={() => setIsChangePasswordOpen(false)}
        username={selectedUser?.username || ""}
        onConfirm={handleChangePasswordConfirm}
      />
    </>
  );
};

export default UserTable;
