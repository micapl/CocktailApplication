import { permanentRedirect } from 'next/navigation'
    export default function MainPage(){
        permanentRedirect(`/dashboard`);
        return (
            <div>
                MainPage - go to the /dashboard page ;D
            </div>
        );
      }