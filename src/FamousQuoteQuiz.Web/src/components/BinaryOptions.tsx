import { Box, Button, Typography } from '@mui/material';
import { binarySuggestedSx, binaryContainerSx, yesButtonSx, noButtonSx } from '../pages/MainPage.styles';

interface BinaryOptionsProps {
  suggestedAuthor: string;
  onAnswer: (answer: string) => void;
  disabled?: boolean;
}

export default function BinaryOptions({ suggestedAuthor, onAnswer, disabled }: BinaryOptionsProps) {
  return (
    <Box>
      <Typography sx={binarySuggestedSx}>{suggestedAuthor}?</Typography>
      <Box sx={binaryContainerSx}>
        <Button
          variant="contained"
          color="success"
          sx={yesButtonSx}
          onClick={() => onAnswer(suggestedAuthor)}
          disabled={disabled}
        >
          Yes
        </Button>
        <Button
          variant="contained"
          color="error"
          sx={noButtonSx}
          onClick={() => onAnswer('__no__')}
          disabled={disabled}
        >
          No
        </Button>
      </Box>
    </Box>
  );
}
