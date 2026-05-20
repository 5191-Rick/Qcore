import { useState } from "react";
import { useUserContext } from "../hooks/useUserContext";
import UserMenu from "./components/UserMenu";
import { FaEye, FaEyeSlash, FaCheck, FaTimes } from "react-icons/fa";
import { changePasswordApi } from "../../api/CredentialApi";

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

const ResetUserPassword = () => {
  const [isSidebarOpen] = useState(true);
  const { username } = useUserContext();

  const [oldPassword, setOldPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");

  const [showOldPassword, setShowOldPassword] = useState(false);
  const [showNewPassword, setShowNewPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);

  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");
  const [isLoading, setIsLoading] = useState(false);

  const navigationItems = [
    {
      id: "account",
      label: "Account",
      submenu: [{ label: "Reset Password", path: "reset-password" }],
    },
  ];

  const validatePassword = (password: string): string | null => {
    if (password.length < 6) {
      return "Password must be at least 6 characters long";
    }
    return null;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");
    setSuccess("");

    if (!oldPassword || !newPassword || !confirmPassword) {
      setError("All fields are required");
      return;
    }

    const passwordError = validatePassword(newPassword);
    if (passwordError) {
      setError(passwordError);
      return;
    }

    if (newPassword !== confirmPassword) {
      setError("New password and confirm password do not match");
      return;
    }

    setIsLoading(true);

    try {
      await changePasswordApi(oldPassword, newPassword);
      setSuccess("Password reset successfully");
      setOldPassword("");
      setNewPassword("");
      setConfirmPassword("");
    } catch (err: any) {
      setError(err?.response?.data?.message || "Failed to reset password");
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="flex h-screen bg-gray-50">
      <div
        className={`${isSidebarOpen ? "w-64" : "w-0"} bg-white border-r border-gray-200 transition-all duration-300 overflow-hidden`}
      >
        <div className="flex items-center justify-center h-20 border-b border-gray-200 px-10">
          <img src="/images/uob_logo.svg" alt="Logo" />
        </div>

        <nav className="py-4 space-y-1">
          {navigationItems.map((item) => (
            <div key={item.id}>
              <div className="px-4 py-3 font-sm text-black">{item.label}</div>

              {item.submenu && (
                <div className="px-2 space-y-1">
                  {item.submenu.map((subItem) => (
                    <div
                      key={subItem.path}
                      className="w-full flex items-center px-3 py-2 text-left rounded-md bg-primary text-white text-sm"
                    >
                      {subItem.label}
                    </div>
                  ))}
                </div>
              )}
            </div>
          ))}
        </nav>
      </div>

      <div className="flex-1 flex flex-col">
        <header className="bg-white border-b border-gray-200 px-3 py-2">
          <div className="flex flex-col gap-2">
            <div className="flex justify-end">
              <UserMenu username={username} />
            </div>

            <hr className="border-t border-gray-300" />

            <div className="flex items-center justify-between">
              <h1 className="text-2xl font-semibold leading-tight py-1">
                Reset Password
              </h1>
            </div>
          </div>
        </header>

        {/* Main Content Area */}
        <main className="flex-1 overflow-auto p-6">
          <div className="max-w-md mx-auto">
            <div className="bg-white rounded-lg shadow p-6">
              <form onSubmit={handleSubmit} className="space-y-4">
                {error && (
                  <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded">
                    {error}
                  </div>
                )}

                {success && (
                  <div className="bg-green-50 border border-green-200 text-green-700 px-4 py-3 rounded">
                    {success}
                  </div>
                )}

                <div>
                  <label
                    htmlFor="oldPassword"
                    className="block text-sm font-medium text-gray-700 mb-1"
                  >
                    Old Password
                  </label>
                  <div className="relative">
                    <input
                      type={showOldPassword ? "text" : "password"}
                      id="oldPassword"
                      value={oldPassword}
                      onChange={(e) => setOldPassword(e.target.value)}
                      className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 pr-10"
                      disabled={isLoading}
                    />
                    <button
                      type="button"
                      onClick={() => setShowOldPassword(!showOldPassword)}
                      className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-500 hover:text-gray-700"
                    >
                      {showOldPassword ? <FaEyeSlash /> : <FaEye />}
                    </button>
                  </div>
                </div>

                <div>
                  <label
                    htmlFor="newPassword"
                    className="block text-sm font-medium text-gray-700 mb-1"
                  >
                    New Password
                  </label>
                  <div className="relative">
                    <input
                      type={showNewPassword ? "text" : "password"}
                      id="newPassword"
                      value={newPassword}
                      onChange={(e) => setNewPassword(e.target.value)}
                      className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 pr-10"
                      disabled={isLoading}
                    />
                    <button
                      type="button"
                      onClick={() => setShowNewPassword(!showNewPassword)}
                      className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-500 hover:text-gray-700"
                    >
                      {showNewPassword ? <FaEyeSlash /> : <FaEye />}
                    </button>
                  </div>
                </div>

                <div>
                  <label
                    htmlFor="confirmPassword"
                    className="block text-sm font-medium text-gray-700 mb-1"
                  >
                    Confirm New Password
                  </label>
                  <div className="relative">
                    <input
                      type={showConfirmPassword ? "text" : "password"}
                      id="confirmPassword"
                      value={confirmPassword}
                      onChange={(e) => setConfirmPassword(e.target.value)}
                      className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 pr-10"
                      disabled={isLoading}
                    />
                    <button
                      type="button"
                      onClick={() =>
                        setShowConfirmPassword(!showConfirmPassword)
                      }
                      className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-500 hover:text-gray-700"
                    >
                      {showConfirmPassword ? <FaEyeSlash /> : <FaEye />}
                    </button>
                  </div>

                  {confirmPassword && (
                    <div className="mt-2 flex items-center gap-2">
                      {newPassword === confirmPassword ? (
                        <>
                          <FaCheck className="text-green-500 text-sm" />
                          <span className="text-sm text-green-600">
                            Passwords match
                          </span>
                        </>
                      ) : (
                        <>
                          <FaTimes className="text-red-500 text-sm" />
                          <span className="text-sm text-red-600">
                            Passwords do not match
                          </span>
                        </>
                      )}
                    </div>
                  )}
                </div>

                <PasswordRequirements password={newPassword} />

                <button
                  type="submit"
                  disabled={isLoading}
                  className="w-full bg-primary text-white py-2 px-4 rounded-md hover:bg-hover focus:outline-none focus:ring-2 focus:ring-red-500 focus:ring-offset-2 disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer"
                >
                  {isLoading ? "Resetting..." : "Reset Password"}
                </button>
              </form>
            </div>
          </div>
        </main>

        {/* Footer */}
        <footer className="bg-white border-t border-gray-200 px-6 py-3">
          <p className="text-sm text-gray-600">© All Rights Reserved</p>
        </footer>
      </div>
    </div>
  );
};

export default ResetUserPassword;
