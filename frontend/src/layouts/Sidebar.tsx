
import { useNavigate, useLocation } from "react-router-dom";
import {
  Avatar,
  Box,
  Button,
  Divider,
  Drawer,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Typography,
} from "@mui/material";

import DashboardOutlinedIcon from "@mui/icons-material/DashboardOutlined";
import FolderOutlinedIcon from "@mui/icons-material/FolderOutlined";
import CalendarMonthOutlinedIcon from "@mui/icons-material/CalendarMonthOutlined";
import GroupsOutlinedIcon from "@mui/icons-material/GroupsOutlined";
import CheckCircleOutline from "@mui/icons-material/CheckCircleOutlineOutlined";
import ChatBubbleOutline from "@mui/icons-material/ChatBubbleOutlineOutlined";
import SettingsOutlinedIcon from "@mui/icons-material/SettingsOutlined";
import LogoutOutlinedIcon from "@mui/icons-material/LogoutOutlined";

import { useAuth } from "../context/AuthContext";

const drawerWidth = 260;

const navigationItems = [
  { label: "Dashboard", icon: <DashboardOutlinedIcon />, path: "/dashboard" },
  { label: "Projects", icon: <FolderOutlinedIcon />, path: "/projects" },
  { label: "My Tasks", icon: <CheckCircleOutline />, path: "/my-tasks" },
  { label: "Sprints", icon: <CalendarMonthOutlinedIcon />, path: "/sprints" },
  { label: "Teams", icon: <GroupsOutlinedIcon />, path: "/teams" },
  { label: "Messages", icon: <ChatBubbleOutline />, path: "/messages" },
];

function Sidebar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const handleLogout = () => {
    logout();
    navigate("/login", { replace: true });
  };

  const initials = `${user?.firstName?.[0] ?? ""}${user?.lastName?.[0] ?? ""}`;

  return (
    <Drawer
      variant="permanent"
      sx={{
        width: drawerWidth,
        flexShrink: 0,
        "& .MuiDrawer-paper": {
          width: drawerWidth,
          boxSizing: "border-box",
          borderRight: "1px solid #E6E3DA",
          backgroundColor: "#FFFFFF",
          display: "flex",
          flexDirection: "column",
        },
      }}
    >
      <Box sx={{ px: 3, py: 3.5 }}>
        <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
          <Box
            sx={{
              width: 40,
              height: 40,
              bgcolor: "#68745B",
              color: "#FFFFFF",
              borderRadius: "11px",
              display: "flex",
              alignItems: "center",
              justifyContent: "center",
              fontSize: 21,
              fontWeight: 800,
              fontFamily: "Manrope, sans-serif",
            }}
          >
            A
          </Box>

          <Box>
            <Typography
              sx={{
                fontFamily: "Manrope, sans-serif",
                fontWeight: 800,
                fontSize: 19,
                color: "#292923",
                lineHeight: 1.2,
              }}
            >
              AgileFlow
            </Typography>

            <Typography sx={{ fontSize: 11, color: "#77766D" }}>
              Project workspace
            </Typography>
          </Box>
        </Box>
      </Box>

      <Divider sx={{ borderColor: "#E6E3DA" }} />

      <Box sx={{ px: 2, pt: 3, flex: 1 }}>
        <Typography
          sx={{
            px: 1.5,
            mb: 1.5,
            fontSize: 10,
            fontWeight: 700,
            letterSpacing: "1.2px",
            color: "#A99F8D",
          }}
        >
          WORKSPACE
        </Typography>

        <List disablePadding>
          {navigationItems.map((item) => {
            const active =
              location.pathname === item.path ||
              (item.path === "/projects" &&
                location.pathname.startsWith("/projects/"));

            return (
              <ListItemButton
                key={item.label}
                onClick={() => navigate(item.path)}
                sx={{
                  mb: 0.5,
                  minHeight: 44,
                  borderRadius: "9px",
                  px: 1.5,
                  color: active ? "#68745B" : "#77766D",
                  backgroundColor: active ? "#DCE3D4" : "transparent",
                  "&:hover": {
                    backgroundColor: active ? "#DCE3D4" : "#F7F6F1",
                  },
                }}
              >
                <ListItemIcon
                  sx={{
                    minWidth: 38,
                    color: "inherit",
                    "& .MuiSvgIcon-root": { fontSize: 20 },
                  }}
                >
                  {item.icon}
                </ListItemIcon>

                <ListItemText
                  primary={item.label}
                  sx={{
                    "& .MuiListItemText-primary": {
                      fontSize: 14,
                      fontWeight: 600,
                    },
                  }}
                />
              </ListItemButton>
            );
          })}
        </List>

        <Typography
          sx={{
            px: 1.5,
            mt: 4,
            mb: 1.5,
            fontSize: 10,
            fontWeight: 700,
            letterSpacing: "1.2px",
            color: "#A99F8D",
          }}
        >
          PREFERENCES
        </Typography>

        <List disablePadding>
          <ListItemButton
            disabled
            sx={{
              borderRadius: "9px",
              minHeight: 44,
              px: 1.5,
              "&.Mui-disabled": {
                opacity: 1,
                color: "#77766D",
              },
            }}
          >
            <ListItemIcon sx={{ minWidth: 38, color: "inherit" }}>
              <SettingsOutlinedIcon sx={{ fontSize: 20 }} />
            </ListItemIcon>

            <ListItemText
              primary="Settings"
              sx={{
                "& .MuiListItemText-primary": {
                  fontSize: 14,
                  fontWeight: 600,
                },
              }}
            />
          </ListItemButton>
        </List>
      </Box>

      <Box sx={{ p: 2 }}>
        <Divider sx={{ mb: 2, borderColor: "#E6E3DA" }} />

        <Box sx={{ display: "flex", alignItems: "center", gap: 1.5, mb: 2 }}>
          <Avatar
            sx={{
              width: 38,
              height: 38,
              bgcolor: "#DCE3D4",
              color: "#56634A",
              fontSize: 13,
              fontWeight: 700,
            }}
          >
            {initials}
          </Avatar>

          <Box sx={{ minWidth: 0, flex: 1 }}>
            <Typography
              sx={{ fontSize: 13, fontWeight: 700, color: "#292923" }}
              noWrap
            >
              {user?.firstName} {user?.lastName}
            </Typography>

            <Typography sx={{ fontSize: 11, color: "#77766D" }} noWrap>
              {user?.email}
            </Typography>
          </Box>
        </Box>

        <Button
          fullWidth
          onClick={handleLogout}
          startIcon={<LogoutOutlinedIcon />}
          sx={{
            justifyContent: "flex-start",
            px: 1.5,
            py: 1,
            color: "#77766D",
            textTransform: "none",
            fontSize: 13,
            borderRadius: "9px",
            "&:hover": {
              bgcolor: "#F7F6F1",
              color: "#292923",
            },
          }}
        >
          Logout
        </Button>
      </Box>
    </Drawer>
  );
}

export default Sidebar;
