import logo from '../assets/corporate-logo.png';

const AppLogo = () => {
  return (
    <div className="flex justify-center mb-6">
      <img
        src={logo}
        alt="Company Logo"
        className="h-20 object-contain"
      />
    </div>
  );
};

export default AppLogo;