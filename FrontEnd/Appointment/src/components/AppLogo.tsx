import logo from '../assets/corporate-logo.png';

const AppLogo = () => {
  return (
    <div className="flex justify-center mb-4">
      <img
        src={logo}
        alt="Company Logo"
        className="h-15 object-contain"
      />
    </div>
  );
};

export default AppLogo;