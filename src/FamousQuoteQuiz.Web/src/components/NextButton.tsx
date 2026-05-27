import { Button } from '@mui/material';
import { nextButtonSx } from '../pages/MainPage.styles';

interface NextButtonProps {
  onClick: () => void;
}

export default function NextButton({ onClick }: NextButtonProps) {
  return (
    <Button variant="contained" sx={nextButtonSx} onClick={onClick}>
      Next
    </Button>
  );
}
