import { useState } from 'react';
import { NavLink, useNavigate } from 'react-router-dom';
import { AppBar, Toolbar, IconButton, Typography, Avatar, Menu, MenuItem } from '@mui/material';
import GridViewIcon from '@mui/icons-material/GridView';
import SettingsIcon from '@mui/icons-material/Settings';
import PeopleIcon from '@mui/icons-material/People';
import FormatQuoteIcon from '@mui/icons-material/FormatQuote';
import EmojiEventsIcon from '@mui/icons-material/EmojiEvents';
import { useUser } from '../context/UserContext';
import { appBarSx, toolbarSx, navLinkSx, titleSx } from './Header.styles';

export default function Header() {
  const { currentUser, clearUser } = useUser();
  const navigate = useNavigate();
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null);

  const handleSwitchUser = () => {
    setAnchorEl(null);
    clearUser();
    navigate('/select-user');
  };

  return (
    <AppBar position="static" sx={appBarSx}>
      <Toolbar sx={toolbarSx}>
        <NavLink to="/" style={{ textDecoration: 'none' }}>
          {({ isActive }) => (
            <IconButton sx={navLinkSx(isActive)} title="Quiz">
              <GridViewIcon fontSize="small" />
            </IconButton>
          )}
        </NavLink>
        <NavLink to="/settings" style={{ textDecoration: 'none' }}>
          {({ isActive }) => (
            <IconButton sx={navLinkSx(isActive)} title="Settings">
              <SettingsIcon fontSize="small" />
            </IconButton>
          )}
        </NavLink>
        {currentUser?.role === 'Admin' && (
          <>
            <NavLink to="/admin/users" style={{ textDecoration: 'none' }}>
              {({ isActive }) => (
                <IconButton sx={navLinkSx(isActive)} title="Users">
                  <PeopleIcon fontSize="small" />
                </IconButton>
              )}
            </NavLink>
            <NavLink to="/admin/quotes" style={{ textDecoration: 'none' }}>
              {({ isActive }) => (
                <IconButton sx={navLinkSx(isActive)} title="Quotes">
                  <FormatQuoteIcon fontSize="small" />
                </IconButton>
              )}
            </NavLink>
            <NavLink to="/admin/achievements" style={{ textDecoration: 'none' }}>
              {({ isActive }) => (
                <IconButton sx={navLinkSx(isActive)} title="Achievements">
                  <EmojiEventsIcon fontSize="small" />
                </IconButton>
              )}
            </NavLink>
          </>
        )}
        <Typography sx={titleSx}>Who Said It?</Typography>
        {currentUser && (
          <>
            <IconButton onClick={(e) => setAnchorEl(e.currentTarget)} sx={{ ml: 1 }}>
              <Avatar sx={{ width: 30, height: 30, fontSize: '0.85rem', bgcolor: '#7c4dff' }}>
                {currentUser.username[0].toUpperCase()}
              </Avatar>
            </IconButton>
            <Menu anchorEl={anchorEl} open={Boolean(anchorEl)} onClose={() => setAnchorEl(null)}>
              <MenuItem disabled sx={{ opacity: '1 !important', fontWeight: 600 }}>
                {currentUser.username}
              </MenuItem>
              <MenuItem onClick={handleSwitchUser}>Switch User</MenuItem>
            </Menu>
          </>
        )}
      </Toolbar>
    </AppBar>
  );
}
