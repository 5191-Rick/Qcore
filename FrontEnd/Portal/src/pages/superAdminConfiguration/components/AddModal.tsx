import React, { useState, useEffect } from "react";

export interface FormField {
  name: string;
  label: string;
  type: "text" | "number" | "email" | "select" | "textarea" | "password";
  placeholder?: string;
  required?: boolean;
  defaultValue?: any;
  maxLength?: number;
  options?: { label: string; value: any }[];
  disabled?: boolean;
  renderCustom?: (
    value: any,
    onChange: (value: any) => void,
    disabled: boolean,
    formData: Record<string, any>,
  ) => React.ReactNode;
}

interface AddModalProps {
  isOpen: boolean;
  onClose: () => void;
  title: string;
  fields: FormField[];
  onConfirm: (formData: Record<string, any>) => Promise<any>;
}

const AddModal: React.FC<AddModalProps> = ({
  isOpen,
  onClose,
  title,
  fields,
  onConfirm,
}) => {
  const [formData, setFormData] = useState<Record<string, any>>({});
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [errors, setErrors] = useState<Record<string, string>>({});

  // Initialize form data when modal opens
  useEffect(() => {
    if (isOpen) {
      const initialData: Record<string, any> = {};
      fields.forEach((field) => {
        initialData[field.name] = field.defaultValue ?? "";
      });
      setFormData(initialData);
      setErrors({});
    }
  }, [isOpen, fields]);

  const handleChange = (name: string, value: any) => {
    setFormData((prev) => ({ ...prev, [name]: value }));
    // Clear error for this field when user types
    if (errors[name]) {
      setErrors((prev) => {
        const newErrors = { ...prev };
        delete newErrors[name];
        return newErrors;
      });
    }
  };

  const validateForm = () => {
    const newErrors: Record<string, string> = {};

    fields.forEach((field) => {
      if (field.required && field.name !== "file") {
        const value = formData[field.name];

        if (
          value === null ||
          value === undefined ||
          value === ""
        ) {
          newErrors[field.name] = `${field.label} is required`;
        }
      }
    });

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async () => {
    if (!validateForm()) return;

    setIsSubmitting(true);
    try {
      await onConfirm(formData);
      onClose();
    } catch (err) {
      console.error("Create failed", err);
    } finally {
      setIsSubmitting(false);
    }
  };

  const renderField = (field: FormField) => {
    const hasError = !!errors[field.name];

    // If custom render function is provided, use it
    if (field.renderCustom) {
      return field.renderCustom(
        formData[field.name],
        (value) => handleChange(field.name, value),
        field.disabled || isSubmitting,
        formData,
      );
    }

    switch (field.type) {
      case "select":
        return (
          <select
            value={formData[field.name] || ""}
            onChange={(e) => handleChange(field.name, e.target.value)}
            disabled={field.disabled || isSubmitting}
            className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 ${
              hasError
                ? "border-red-500 focus:ring-red-500"
                : "border-gray-300 focus:ring-blue-500"
            } ${field.disabled ? "bg-gray-100 cursor-not-allowed" : ""}`}
          >
            {/* <option value="">Select {field.label}</option> */}{" "}
            {/* useless. removed */}
            {field.options?.map((option) => (
              <option key={option.value} value={option.value}>
                {option.label}
              </option>
            ))}
          </select>
        );

      case "textarea":
        return (
          <textarea
            value={formData[field.name] || ""}
            onChange={(e) => handleChange(field.name, e.target.value)}
            placeholder={field.placeholder}
            disabled={field.disabled || isSubmitting}
            maxLength={field.maxLength}
            rows={4}
            className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 resize-none ${
              hasError
                ? "border-red-500 focus:ring-red-500"
                : "border-gray-300 focus:ring-blue-500"
            } ${field.disabled ? "bg-gray-100 cursor-not-allowed" : ""}`}
          />
        );

      default:
        return (
          <input
            type={field.type}
            maxLength={field.maxLength}
            value={formData[field.name] || ""}
            onChange={(e) =>
              handleChange(
                field.name,
                field.type === "number"
                  ? Number(e.target.value)
                  : e.target.value,
              )
            }
            placeholder={field.placeholder}
            disabled={field.disabled || isSubmitting}
            className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2${
              hasError
                ? "border-red-500 focus:ring-red-500"
                : "border-gray-300 focus:ring-blue-500"
            } ${field.disabled ? "bg-gray-100 cursor-not-allowed" : ""}`}
          />
        );
    }
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 bg-white bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl max-w-2xl w-full mx-4 max-h-[90vh] overflow-hidden flex flex-col">
        {/* Header */}
        <div className="bg-primary flex items-center justify-between px-6 py-4 border-b border-gray-200">
          <h2 className="text-xl font-semibold text-white">{title}</h2>
          <button
            onClick={onClose}
            disabled={isSubmitting}
            className="text-white hover:text-gray-600 transition-colors cursor-pointer"
          >
            ✕
          </button>
        </div>

        {/* Content */}
        <div className="px-6 py-6 overflow-y-auto flex-1">
          <div className="space-y-4">
            {fields.map((field) => (
              <div key={field.name}>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  {field.label}
                  {field.required && (
                    <span className="text-red-500 ml-1">*</span>
                  )}
                </label>
                {renderField(field)}
                {errors[field.name] && (
                  <p className="text-red-500 text-sm mt-1">
                    {errors[field.name]}
                  </p>
                )}
              </div>
            ))}
          </div>
        </div>

        {/* Footer */}
        <div className="flex items-center justify-end gap-3 px-6 py-4 bg-gray-50 border-t border-gray-200">
          <button
            onClick={onClose}
            disabled={isSubmitting}
            className="px-4 py-2 text-gray-700 bg-white border border-gray-300 rounded hover:bg-gray-50 transition-colors disabled:opacity-50 cursor-pointer"
          >
            Cancel
          </button>
          <button
            onClick={handleSubmit}
            disabled={isSubmitting}
            className="px-4 py-2 text-white bg-primary rounded hover:bg-red-700 disabled:bg-red-400 disabled:cursor-not-allowed transition-colors cursor-pointer"
          >
            {isSubmitting ? "Creating..." : "Create"}
          </button>
        </div>
      </div>
    </div>
  );
};

export default AddModal;

