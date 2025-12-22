import React from 'react';

interface TvLayoutProps {
  children: React.ReactNode;
}

export default function TvLayout({ children }: TvLayoutProps) {
  return (
    <div className="w-full h-full flex items-center justify-center bg-gray-100">
      <div
        className="bg-white border border-gray-300 rounded-md"
        style={{
          width: '900px',
          padding: '48px'
        }}
      >
        {children}
      </div>
    </div>
  );
}
