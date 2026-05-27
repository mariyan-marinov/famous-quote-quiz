import { Box, Button } from '@mui/material';
import { mcContainerSx, mcOptionSx } from '../pages/MainPage.styles';

interface MultipleChoiceOptionsProps {
  options: string[];
  onAnswer: (answer: string) => void;
  disabled?: boolean;
}

export default function MultipleChoiceOptions({ options, onAnswer, disabled }: MultipleChoiceOptionsProps) {
  return (
    <Box sx={mcContainerSx}>
      {options.map((option) => (
        <Button
          key={option}
          variant="contained"
          sx={mcOptionSx}
          onClick={() => onAnswer(option)}
          disabled={disabled}
        >
          → {option}
        </Button>
      ))}
    </Box>
  );
}
