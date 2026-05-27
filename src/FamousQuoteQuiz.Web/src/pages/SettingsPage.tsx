import { Box, Typography, Card, Button, Stack } from '@mui/material';
import { useGameMode } from '../context/GameModeContext';
import { GameMode } from '../types';
import { containerSx, titleSx, groupCardSx, optionButtonSx } from './SettingsPage.styles';

export default function SettingsPage() {
  const { mode, setMode } = useGameMode();

  return (
    <Box sx={containerSx}>
      <Typography sx={titleSx}>Settings</Typography>
      <Card sx={groupCardSx} elevation={0}>
        <Typography variant="body2" color="textSecondary" sx={{ mb: 2 }}>
          Game Mode
        </Typography>
        <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2}>
          <Button
            sx={optionButtonSx(mode === GameMode.Binary)}
            onClick={() => setMode(GameMode.Binary)}
          >
            <Typography sx={{ fontWeight: 600, color: '#333' }}>Binary (Yes / No)</Typography>
            <Typography variant="caption" color="textSecondary">
              A quote is shown with one suggested author. Answer Yes or No.
            </Typography>
          </Button>
          <Button
            sx={optionButtonSx(mode === GameMode.MultipleChoice)}
            onClick={() => setMode(GameMode.MultipleChoice)}
          >
            <Typography sx={{ fontWeight: 600, color: '#333' }}>Multiple Choice</Typography>
            <Typography variant="caption" color="textSecondary">
              A quote is shown with three possible authors. Pick the correct one.
            </Typography>
          </Button>
        </Stack>
      </Card>
    </Box>
  );
}
