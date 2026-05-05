import React, { useState, useEffect } from "react";

export interface FormField {
  name: string;
  label: string;
  type: "text" | "number" | "email" | "select" | "textarea" | "multi-select";
  value: any;
  maxLength?: number;
  placeholder?: string;
  required?: boolean;
  options?: { label: string; value: any }[]; // For select fields
  disabled?: boolean;
  renderCustom?: (
    value: any,
    onChange: (value: any) => void,
    disabled: boolean,
    formData: Record<string, any>,
  ) => React.ReactNode;
  min?: number;
  max?: number;
  pattern?: string;
  validate?: (value: any) => string | undefined;
}

interface EditModalProps {
  isOpen: boolean;
  onClose: () => void;
  title: string;
  fields: FormField[];
  onConfirm: (formData: Record<string, any>) => Promise<any>;
}

const EditModal: React.FC<EditModalProps> = ({
  isOpen,
  onClose,
  title,
  fields,
  onConfirm,
}) => {
  const [formData, setFormData] = useState<Record<string, any>>({});
  const [isSaving, setIsSaving] = useState(false);
  const [errors, setErrors] = useState<Record<string, string>>({});

  // Initialize form data when fields change
  useEffect(() => {
    const initialData: Record<string, any> = {};
    fields.forEach((field) => {
      initialData[field.name] = field.value;
    });
    setFormData(initialData);
    setErrors({});
  }, [fields, isOpen]);

  const handleChange = (name: string, value: any) => {
    setFormData((prev) => ({ ...prev, [name]: value }));

    const field = fields.find((f) => f.name === name);
    if (!field) return;

    let newError: string | undefined = undefined;

    if (field.required && !value && value !== 0) {
      newError = `${field.label} is required`;
    }

    if (
      !newError &&
      field.type === "number" &&
      value !== undefined &&
      value !== ""
    ) {
      const numValue = Number(value);
      if (field.min !== undefined && numValue < field.min) {
        newError = `${field.label} must be at least ${field.min}`;
      }
      if (field.max !== undefined && numValue > field.max) {
        newError = `${field.label} must not exceed ${field.max}`;
      }
    }

    if (!newError && field.pattern && value) {
      const regex = new RegExp(field.pattern);
      if (!regex.test(value)) {
        newError = `${field.label} format is invalid`;
      }
    }

    if (!newError && field.validate) {
      newError = field.validate(value);
    }

    setErrors((prev) => {
      const newErrors = { ...prev };
      if (newError) {
        newErrors[name] = newError;
      } else {
        delete newErrors[name];
      }
      return newErrors;
    });
  };

  const validateForm = () => {
    const newErrors: Record<string, string> = {};

    fields.forEach((field) => {
      const value = formData[field.name];
      if (field.required && !value && value !== 0) {
        newErrors[field.name] = `${field.label} is required`;
      }

      if (field.type === "number" && value !== undefined && value !== "") {
        const numValue = Number(value);
        if (field.min !== undefined && numValue < field.min) {
          newErrors[field.name] =
            `${field.label} must be at least ${field.min}`;
          return;
        }
        if (field.max !== undefined && numValue > field.max) {
          newErrors[field.name] = `${field.label} must not exceed ${field.max}`;
          return;
        }
      }

      if (field.pattern && value) {
        const regex = new RegExp(field.pattern);
        if (!regex.test(value)) {
          newErrors[field.name] = `${field.label} is in an invalid format`;
          return;
        }
      }

      if (field.validate) {
        const error = field.validate(value);
        if (error) {
          newErrors[field.name] = error;
          return;
        }
      }
    });

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async () => {
    if (!validateForm()) return;

    setIsSaving(true);
    try {
      await onConfirm(formData);
      onClose();
    } catch (err) {
      console.error("Save failed", err);
      alert("Save failed. Please try again.");
    } finally {
      setIsSaving(false);
    }
  };

  const renderField = (field: FormField) => {
    const hasError = !!errors[field.name];

    // If custom render function is provided, use it
    if (field.renderCustom) {
      return field.renderCustom(
        formData[field.name],
        (value) => handleChange(field.name, value),
        field.disabled || isSaving,
        formData,
      );
    }

    switch (field.type) {
      case "select":
        return (
          <select
            value={formData[field.name] || ""}
            onChange={(e) => handleChange(field.name, e.target.value)}
            disabled={field.disabled || isSaving}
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
            disabled={field.disabled || isSaving}
            rows={4}
            maxLength={field.maxLength}
            className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 resize-none ${
              hasError
                ? "border-red-500 focus:ring-red-500"
                : "border-gray-300 focus:ring-blue-500"
            } ${field.disabled ? "bg-gray-100 cursor-not-allowed" : ""}`}
          />
        );

      case "number":
        return (
          <input
            type="number"
            value={formData[field.name] ?? ""}
            onChange={(e) =>
              handleChange(
                field.name,
                e.target.value === "" ? "" : Number(e.target.value),
              )
            }
            maxLength={field.maxLength}
            placeholder={field.placeholder}
            disabled={field.disabled || isSaving}
            min={field.min}
            max={field.max}
            className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 ${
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
            value={formData[field.name] || ""}
            onChange={(e) =>
              handleChange(
                field.name,
                field.type === "number"
                  ? Number(e.target.value)
                  : e.target.value,
              )
            }
            maxLength={field.maxLength}
            placeholder={field.placeholder}
            disabled={field.disabled || isSaving}
            pattern={field.pattern}
            className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 ${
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
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl max-w-2xl w-full mx-4 max-h-[90vh] overflow-hidden flex flex-col">
        {/* Header */}
        <div className="bg-primary flex items-center justify-between px-6 py-4 border-b border-gray-200">
          <h2 className="text-xl font-semibold text-white">{title}</h2>
          <button
            onClick={onClose}
            disabled={isSaving}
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
            disabled={isSaving}
            className="px-4 py-2 text-gray-700 bg-white border border-gray-300 rounded hover:bg-gray-50 transition-colors disabled:opacity-50 cursor-pointer"
          >
            Cancel
          </button>
          <button
            onClick={handleSubmit}
            disabled={isSaving}
            className="px-4 py-2 text-white bg-primary rounded hover:bg-red-700 disabled:opacity-30 disabled:cursor-not-allowed transition-colors cursor-pointer"
          >
            {isSaving ? "Saving..." : "Save Changes"}
          </button>
        </div>
      </div>
    </div>
  );
};

export default EditModal;
