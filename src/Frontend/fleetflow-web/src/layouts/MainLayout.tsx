import { useState } from 'react';

import {
  AppBar,
  Box,
  Divider,
  Drawer,
  IconButton,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Toolbar,
  Typography,
} from '@mui/material';

import DashboardIcon from '@mui/icons-material/Dashboard';
import LocalShippingIcon from '@mui/icons-material/LocalShipping';
import PeopleIcon from '@mui/icons-material/People';
import AssignmentIcon from '@mui/icons-material/Assignment';
import DescriptionIcon from '@mui/icons-material/Description';
import SettingsIcon from '@mui/icons-material/Settings';
import MenuIcon from '@mui/icons-material/Menu';

import {
  Outlet,
  useNavigate,
  useLocation,
} from 'react-router';

const drawerWidth = 250;

const navigationItems = [
  {
    label: 'Dashboard',
    path: '/dashboard',
    icon: <DashboardIcon />,
  },
  {
    label: 'Vehicles',
    path: '/vehicles',
    icon: <LocalShippingIcon />,
  },
  {
    label: 'Drivers',
    path: '/drivers',
    icon: <PeopleIcon />,
  },
  {
    label: 'Transports',
    path: '/transports',
    icon: <AssignmentIcon />,
  },
  {
    label: 'Documents',
    path: '/documents',
    icon: <DescriptionIcon />,
  },
  {
    label: 'Settings',
    path: '/settings',
    icon: <SettingsIcon />,
  },
];

export default function MainLayout() {
  const navigate = useNavigate();
  const location = useLocation();

  const [mobileOpen, setMobileOpen] = useState(false);

  const activeItem = navigationItems.find(
    (item) =>
      location.pathname === item.path ||
      location.pathname.startsWith(`${item.path}/`)
  );

  const sidebar = (
    <>
      <Box
        sx={{
          px: 3,
          py: 3,
          display: 'flex',
          alignItems: 'center',
          gap: 1.5,
        }}
      >
        <LocalShippingIcon
          sx={{ fontSize: 32, color: '#60A5FA' }}
        />

        <Typography variant="h5" sx={{ fontWeight: 700 }}>
          FleetFlow
        </Typography>
      </Box>

      <Divider sx={{ borderColor: '#334155' }} />

      <Typography
        sx={{
          px: 3,
          mt: 3,
          mb: 1,
          fontSize: 11,
          letterSpacing: 1.5,
          color: '#94A3B8',
        }}
      >
        WORKSPACE
      </Typography>

      <List sx={{ px: 1.5 }}>
        {navigationItems.map((item) => {
          const selected =
            location.pathname === item.path ||
            location.pathname.startsWith(`${item.path}/`);

          return (
            <ListItemButton
              key={item.path}
              selected={selected}
              onClick={() => {
                navigate(item.path);
                setMobileOpen(false);
              }}
              sx={{
                mb: 0.5,
                borderRadius: 2,
                color: '#CBD5E1',

                '&.Mui-selected': {
                  backgroundColor: '#2563EB',
                  color: '#FFFFFF',
                },

                '&.Mui-selected:hover': {
                  backgroundColor: '#1D4ED8',
                },

                '&:hover': {
                  backgroundColor: '#243B55',
                },
              }}
            >
              <ListItemIcon
                sx={{
                  minWidth: 42,
                  color: 'inherit',
                }}
              >
                {item.icon}
              </ListItemIcon>

              <ListItemText primary={item.label} />
            </ListItemButton>
          );
        })}
      </List>

      <Box sx={{ flexGrow: 1 }} />

      <Divider sx={{ borderColor: '#334155' }} />

      <Box sx={{ p: 3 }}>
        <Typography variant="body2" sx={{ fontWeight: 600 }}>
          Development workspace
        </Typography>

        <Typography
          variant="caption"
          sx={{ color: '#94A3B8' }}
        >
          FleetFlow v0.1.0
        </Typography>
      </Box>
    </>
  );

  const drawerPaperStyles = {
    width: drawerWidth,
    boxSizing: 'border-box',
    backgroundColor: '#14253D',
    color: '#FFFFFF',
    borderRight: 'none',
  } as const;

  return (
    <Box sx={{ display: 'flex', minHeight: '100vh' }}>
      <AppBar
        position="fixed"
        color="inherit"
        elevation={0}
        sx={{
          width: {
            xs: '100%',
            md: `calc(100% - ${drawerWidth}px)`,
          },
          ml: { md: `${drawerWidth}px` },
          borderBottom: '1px solid #E2E8F0',
        }}
      >
        <Toolbar>
          <IconButton
            aria-label="Open navigation"
            onClick={() => setMobileOpen(true)}
            sx={{
              mr: 2,
              display: { md: 'none' },
            }}
          >
            <MenuIcon />
          </IconButton>

          <Typography variant="body1" sx={{ fontWeight: 500 }}>
            {activeItem?.label ?? 'FleetFlow'}
          </Typography>

          <Box sx={{ flexGrow: 1 }} />

          <Typography variant="body2" color="text.secondary">
            Fleet Management System
          </Typography>
        </Toolbar>
      </AppBar>

      <Drawer
        variant="permanent"
        sx={{
          display: { xs: 'none', md: 'block' },
          width: drawerWidth,
          flexShrink: 0,
          '& .MuiDrawer-paper': drawerPaperStyles,
        }}
      >
        {sidebar}
      </Drawer>

      <Drawer
        variant="temporary"
        open={mobileOpen}
        onClose={() => setMobileOpen(false)}
        sx={{
          display: { xs: 'block', md: 'none' },
          '& .MuiDrawer-paper': drawerPaperStyles,
        }}
      >
        {sidebar}
      </Drawer>

      <Box
        component="main"
        sx={{
          flexGrow: 1,
          minWidth: 0,
          p: { xs: 2, md: 4 },
        }}
      >
        <Toolbar />

        <Outlet />
      </Box>
    </Box>
  );
}