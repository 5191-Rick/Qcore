import logo from '../assets/evantek-logo.png';

const AppLogo = () => {
  return (
    <div className="flex justify-center mb-4">
      <img
        src={logo}
        alt="Company Logo"
        className="h-13 object-contain"
      />
    </div>
  );
};

export default AppLogo;